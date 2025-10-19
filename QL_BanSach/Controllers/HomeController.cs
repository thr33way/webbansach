using Microsoft.AspNetCore.Mvc;
using QL_BanSach.Models;
using System.Diagnostics;
using Microsoft.Data.SqlClient;


namespace QL_BanSach.Controllers
{
    public class HomeController : Controller
    {


        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Đặt đoạn code này bên trong class HomeController
        public IActionResult Books(string searchString)
        {
            // 1. Lưu lại từ khóa tìm kiếm để hiển thị lại trên View
            ViewBag.CurrentFilter = searchString;

            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            List<Book> listSach = new List<Book>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 2. Bắt đầu với câu truy vấn cơ bản
                string query = "SELECT * FROM Sach";

                // 3. Nếu có từ khóa tìm kiếm (searchString không rỗng)
                if (!String.IsNullOrEmpty(searchString))
                {
                    // Nối thêm mệnh đề WHERE để lọc theo TenSach
                    // Dùng LIKE và %..% để tìm kiếm gần đúng
                    query += " WHERE TenSach LIKE @searchParam";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                // 4. Thêm tham số @searchParam một cách an toàn (chống SQL Injection)
                if (!String.IsNullOrEmpty(searchString))
                {
                    cmd.Parameters.AddWithValue("@searchParam", "%" + searchString + "%");
                }

                // 5. Phần đọc dữ liệu giữ nguyên như cũ
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listSach.Add(new Book
                        {
                            MaSach = Convert.ToInt32(reader["MaSach"]),
                            TenSach = reader["TenSach"].ToString(),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            AnhBia = reader["AnhBia"].ToString(),
                        });
                    }
                }
            }
            return View(listSach);
        }
        public IActionResult Details(int id)
        {
            // 1. Chuẩn bị chuỗi kết nối (Giống hệt bước trước)
            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            Book book = null; // Tạo một đối tượng sách rỗng

            // 2. Tạo kết nối
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 3. Viết câu truy vấn JOIN để lấy đủ thông tin
                // Câu lệnh này an toàn hơn vì dùng tham số @id, chống được lỗi SQL Injection
                string query = "SELECT s.*, cd.TenChuDe, nxb.TenNXB " +
                               "FROM Sach s " +
                               "LEFT JOIN ChuDe cd ON s.MaChuDe = cd.MaChuDe " +
                               "LEFT JOIN NhaXuatBan nxb ON s.MaNXB = nxb.MaNXB " +
                               "WHERE s.MaSach = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                // 4. Gán giá trị cho tham số @id
                cmd.Parameters.AddWithValue("@id", id);

                // 5. Thực thi và đọc dữ liệu
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Chỉ cần đọc 1 dòng duy nhất nên dùng 'if' là đủ
                    if (reader.Read())
                    {
                        // 6. Gán dữ liệu từ reader vào đối tượng sách
                        book = new Book
                        {
                            MaSach = Convert.ToInt32(reader["MaSach"]),
                            TenSach = reader["TenSach"].ToString(),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            MoTa = reader["MoTa"].ToString(),
                            AnhBia = reader["AnhBia"].ToString(),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                            TenChuDe = reader["TenChuDe"].ToString(),
                            TenNXB = reader["TenNXB"].ToString(),
                            NgayCapNhat = reader["NgayCapNhat"] as DateTime? // Cách xử lý giá trị có thể NULL
                        };
                    }
                }
            }

            // 7. Xử lý trường hợp không tìm thấy sách
            if (book == null)
            {
                return NotFound(); // Trả về trang lỗi 404
            }

            // 8. Gửi đối tượng sách qua View để hiển thị
            return View(book);
        }

        // GET: Hiển thị form thêm mới
        public IActionResult Create()
        {
            // Logic để lấy danh sách Chủ đề và NXB cho dropdown list
            // (Chúng ta sẽ hoàn thiện phần này sau, bây giờ cứ để trống)
            return View();
        }

        // POST: Nhận dữ liệu từ form và lưu vào DB
        [HttpPost]
        public IActionResult Create(Book newBook)
        {
            // 1. Kiểm tra xem dữ liệu người dùng gửi lên có hợp lệ không
            if (!ModelState.IsValid)
            {
                return View(newBook); // Nếu không hợp lệ, trả lại form kèm dữ liệu đã nhập
            }

            // 2. Chuẩn bị chuỗi kết nối
            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            // 3. Mở kết nối và thực thi lệnh INSERT
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // Dùng tham số hóa để tránh SQL Injection
                string query = "INSERT INTO Sach (TenSach, GiaBan, MoTa, AnhBia, SoLuongTon, MaChuDe, MaNXB) " +
                               "VALUES (@TenSach, @GiaBan, @MoTa, @AnhBia, @SoLuongTon, @MaChuDe, @MaNXB)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // 4. Gán giá trị từ 'newBook' vào các tham số
                    cmd.Parameters.AddWithValue("@TenSach", newBook.TenSach);
                    cmd.Parameters.AddWithValue("@GiaBan", newBook.GiaBan);
                    cmd.Parameters.AddWithValue("@MoTa", (object)newBook.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AnhBia", (object)newBook.AnhBia ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoLuongTon", (object)newBook.SoLuongTon ?? DBNull.Value);

                    // Hiện tại chúng ta chưa có dropdown nên sẽ gán tạm giá trị mặc định
                    // Thay các số 1, 1 bằng MaChuDe và MaNXB có thật trong DB của em
                    cmd.Parameters.AddWithValue("@MaChuDe", 1);
                    cmd.Parameters.AddWithValue("@MaNXB", 1);

                    // 5. Thực thi câu lệnh
                    cmd.ExecuteNonQuery();
                }
            }

            // 6. Sau khi thêm thành công, chuyển hướng người dùng về trang danh sách
            return RedirectToAction("Books");
        }

        // GET: Lấy thông tin sách cũ và hiển thị form chỉnh sửa
        public IActionResult Edit(int id)
        {
            // Logic của hàm này gần như y hệt hàm Details(id)
            // 1. Chuẩn bị chuỗi kết nối
            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            Book book = null;

            // 2. Lấy đối tượng sách cần sửa từ DB
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Sach WHERE MaSach = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        book = new Book
                        {
                            MaSach = Convert.ToInt32(reader["MaSach"]),
                            TenSach = reader["TenSach"].ToString(),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            MoTa = reader["MoTa"].ToString(),
                            AnhBia = reader["AnhBia"].ToString(),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"])
                        };
                    }
                }
            }

            // 3. Nếu không tìm thấy sách, trả về lỗi 404
            if (book == null)
            {
                return NotFound();
            }

            // 4. Trả về View Edit.cshtml cùng với dữ liệu sách
            return View(book);
        }

        // POST: Nhận dữ liệu từ form và cập nhật vào DB
        [HttpPost]
        public IActionResult Update(Book bookToUpdate)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", bookToUpdate); // Nếu dữ liệu không hợp lệ, trả về form Edit
            }

            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // Câu lệnh UPDATE trong SQL
                string query = "UPDATE Sach SET TenSach = @TenSach, GiaBan = @GiaBan, MoTa = @MoTa, " +
                               "AnhBia = @AnhBia, SoLuongTon = @SoLuongTon " +
                               "WHERE MaSach = @MaSach";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Gán giá trị từ model vào các tham số
                    cmd.Parameters.AddWithValue("@TenSach", bookToUpdate.TenSach);
                    cmd.Parameters.AddWithValue("@GiaBan", bookToUpdate.GiaBan);
                    cmd.Parameters.AddWithValue("@MoTa", (object)bookToUpdate.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AnhBia", (object)bookToUpdate.AnhBia ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoLuongTon", (object)bookToUpdate.SoLuongTon ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaSach", bookToUpdate.MaSach); // Rất quan trọng: phải có MaSach để biết update dòng nào

                    cmd.ExecuteNonQuery(); // Thực thi lệnh
                }
            }

            // Sau khi cập nhật thành công, chuyển hướng về trang chi tiết của sách đó
            return RedirectToAction("Details", new { id = bookToUpdate.MaSach });
        }
        // GET: Hiển thị trang xác nhận xóa
        public IActionResult Delete(int id)
        {
            // Logic y hệt hàm Details(id) và Edit(id)
            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            Book book = null;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Sach WHERE MaSach = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        book = new Book
                        {
                            MaSach = Convert.ToInt32(reader["MaSach"]),
                            TenSach = reader["TenSach"].ToString(),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"])
                            // Lấy các trường cần thiết để hiển thị xác nhận
                        };
                    }
                }
            }

            if (book == null)
            {
                return NotFound();
            }

            // Gửi sách cần xóa đến View Delete.cshtml
            return View(book);
        }

        // POST: Xử lý xóa sách sau khi người dùng xác nhận
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string connStr = "Server=DESKTOP-NBCGONJ;Database=QuanLySach;Trusted_Connection=True;TrustServerCertificate=True;";
            // !!! NHỚ THAY TÊN SERVER CỦA EM VÀO ĐÂY !!!

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // BƯỚC 1: Xóa các dòng liên quan trong bảng ThamGia trước
                string deleteThamGiaQuery = "DELETE FROM ThamGia WHERE MaSach = @id";
                using (SqlCommand cmd = new SqlCommand(deleteThamGiaQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery(); // Thực thi lệnh xóa trong ThamGia
                }

                // BƯỚC 2: Sau khi xóa ràng buộc, tiến hành xóa sách trong bảng Sach
                string deleteSachQuery = "DELETE FROM Sach WHERE MaSach = @id";
                using (SqlCommand cmd = new SqlCommand(deleteSachQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery(); // Thực thi lệnh xóa trong Sach
                }
            }

            // Sau khi xóa thành công, chuyển hướng về trang danh sách
            return RedirectToAction("Books");
        }


    }
}

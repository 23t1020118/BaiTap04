using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    public interface IThucThe
    {
        int Id { get; }
    }

    public class KhongTimThayException : Exception
    {
        public int Id { get; }

        public KhongTimThayException(int id, string message) : base(message)
        {
            Id = id;
        }
    }

    public class KhoDuLieu<T> where T : IThucThe
    {
        private readonly Dictionary<int, T> _duLieu = new();

        public void Them(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (_duLieu.ContainsKey(item.Id))
                throw new InvalidOperationException($"Phần tử có Id = {item.Id} đã tồn tại!");

            _duLieu.Add(item.Id, item);
        }

        public void XoaTheoId(int id)
        {
            if (!_duLieu.Remove(id))
                throw new KhongTimThayException(id, $"Không tìm thấy phần tử có Id = {id} để xoá.");
        }

        public T TimTheoId(int id)
        {
            if (_duLieu.TryGetValue(id, out T? item))
                return item;

            throw new KhongTimThayException(id, $"Không tìm thấy phần tử có Id = {id}.");
        }

        public IEnumerable<T> LayTatCa() => _duLieu.Values;
    }

    public class SinhVien : IThucThe
    {
        public int Id { get; set; }
        public string Ten { get; set; } = string.Empty;

        public override string ToString() => $"[{Id}] {Ten}";
    }

    class ProgramBai1
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var khoSV = new KhoDuLieu<SinhVien>();

            while (true)
            {
                Console.WriteLine("\n--- QUẢN LÝ KHO SINH VIÊN ---");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Tìm sinh viên theo Id");
                Console.WriteLine("3. Xoá sinh viên theo Id");
                Console.WriteLine("4. Hiển thị tất cả");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                string? chon = Console.ReadLine();
                if (chon == "0") break;

                try
                {
                    switch (chon)
                    {
                        case "1":
                            Console.Write("Nhập Id (số nguyên): ");
                            if (!int.TryParse(Console.ReadLine(), out int idThem))
                            {
                                Console.WriteLine("Id phải là số nguyên hợp lệ!");
                                break;
                            }

                            Console.Write("Nhập tên sinh viên: ");
                            string ten = Console.ReadLine()?.Trim() ?? string.Empty;
                            if (string.IsNullOrEmpty(ten))
                            {
                                Console.WriteLine("Tên không được để trống!");
                                break;
                            }

                            khoSV.Them(new SinhVien { Id = idThem, Ten = ten });
                            Console.WriteLine("Đã thêm thành công!");
                            break;

                        case "2":
                            Console.Write("Nhập Id cần tìm: ");
                            if (!int.TryParse(Console.ReadLine(), out int idTim))
                            {
                                Console.WriteLine("Id phải là số nguyên hợp lệ!");
                                break;
                            }

                            var sv = khoSV.TimTheoId(idTim);
                            Console.WriteLine("Kết quả tìm thấy: " + sv);
                            break;

                        case "3":
                            Console.Write("Nhập Id cần xoá: ");
                            if (!int.TryParse(Console.ReadLine(), out int idXoa))
                            {
                                Console.WriteLine("Id phải là số nguyên hợp lệ!");
                                break;
                            }

                            khoSV.XoaTheoId(idXoa);
                            Console.WriteLine($"Đã xoá sinh viên có Id = {idXoa}.");
                            break;

                        case "4":
                            Console.WriteLine("Danh sách sinh viên trong kho:");
                            foreach (var item in khoSV.LayTatCa())
                                Console.WriteLine("- " + item);
                            break;

                        default:
                            Console.WriteLine("Lựa chọn không hợp lệ.");
                            break;
                    }
                }
                catch (KhongTimThayException ex)
                {
                    Console.WriteLine($"[Lỗi nghiệp vụ - Id={ex.Id}]: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"[Lỗi]: {ex.Message}");
                }
            }
        }
    }
}
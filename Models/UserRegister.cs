
using System.ComponentModel.DataAnnotations;
using System;

public class UserRegisterViewModel
{
    [Required(ErrorMessage = "Tên đầy đủ bắt buộc nhập")]
    [MinLength(3, ErrorMessage = "Tên đầy đủ phải có ít nhất 3 ký tự")]
    [MaxLength(30, ErrorMessage = "Tên đầy đủ không được quá 30 ký tự")]
    public string fullname { get; set; } = "";
    [Required(ErrorMessage = "Email đầy đủ bắt buộc nhập")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string email { get; set; } = "";
    [Required(ErrorMessage = "Số điện thoại đầy đủ bắt buộc nhập")]
    [RegularExpression("^(?!0+$)(\\+\\d{1,3}[- ]?)?(?!0+$)\\d{10,12}$", ErrorMessage = "Số điện thoại phải từ 10 đến 12 số")]
    public string phone { get; set; } = "";
    public string address { get; set; } = "";
    [MinLength(10, ErrorMessage = "Tin nhắn phải có ít nhất 10 ký tự")]
    public string message { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng chọn một dịch vụ")]
    public string service { get; set; }
    [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý điều khoản trước khi xác nhận")]
    public bool agree { get; set; }
}
public class UserRegister
{
    [Required(ErrorMessage = "Tên đầy đủ bắt buộc nhập")]
    [MinLength(3, ErrorMessage = "Tên đầy đủ phải có ít nhất 3 ký tự")]
    [MaxLength(30, ErrorMessage = "Tên đầy đủ không được quá 30 ký tự")]
    public string fullname { get; set; } = "";
    [Required(ErrorMessage = "Email đầy đủ bắt buộc nhập")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string email { get; set; } = "";
    [Required(ErrorMessage = "Số điện thoại đầy đủ bắt buộc nhập")]
    [RegularExpression("^(?!0+$)(\\+\\d{1,3}[- ]?)?(?!0+$)\\d{10,12}$", ErrorMessage = "Số điện thoại phải từ 10 đến 12 số")]
    public string phone { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng chọn một khoá học")]
    public string course { get; set; } = "";  
    public bool studymode { get; set; } = false;
    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
    [RegularExpression(@"^(20\d{2})-(0[1-9]|1[0-2])-(0[1-9]|[12][0-9]|3[01])$", ErrorMessage = "Ngày không hợp lệ")]
    public DateTime? date { get; set; }

    [MinLength(10, ErrorMessage = "Bình luận phải có ít nhất 10 ký tự")]
    public string comment { get; set; } = "";
    [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý điều khoản trước khi xác nhận")]
    public bool agree { get; set; }
}
// ReSharper disable once CheckNamespace
namespace BD.WTTS.Models;

/// <summary>
/// 用户资料模型类 3.0.0 rc4 及以上使用
/// </summary>
[MPObj, MP2Obj(GenerateType.VersionTolerant, SerializeLayout.Explicit)]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class IdentityUserInfoDTO_v1 :
#if MVVM_VM
    BaseNotifyPropertyChanged,
#endif
    IUserDTO, IBirthDateTimeZone
{
    [MPKey(0), MP2Key(0)]
    public Guid Id { get; set; }

    [MPKey(1), MP2Key(1)]
#if MVVM_VM
    [Reactive]
    public partial string NickName { get; set; } = string.Empty;
#else
    public string NickName { get; set; } = string.Empty;
#endif

    [MPKey(2), MP2Key(2)]
    public Guid Avatar { get; set; }

    /// <summary>
    /// 经验值
    /// </summary>
    [MPKey(3), MP2Key(3)]
#if MVVM_VM
    [Reactive]
    public partial uint Experience { get; set; }
#else
    public uint Experience { get; set; }
#endif

    /// <summary>
    /// 余额
    /// </summary>
    [MPKey(4), MP2Key(4)]
    public decimal Balance { get; set; }

    /// <summary>
    /// 账号等级
    /// </summary>
    [MPKey(5), MP2Key(5)]
#if MVVM_VM
    [Reactive]
    public partial byte Level { get; set; }
#else
    public byte Level { get; set; }
#endif

    [MPKey(6), MP2Key(6)]
#if MVVM_VM
    [Reactive]
    public partial long? SteamAccountId { get; set; }
#else
    public long? SteamAccountId { get; set; }
#endif

    [MPKey(7), MP2Key(7)]
    public Gender Gender { get; set; }

    #region BirthDate(Only the current login user has value)

    [MPKey(8), MP2Key(8)]
    public DateTime? BirthDate { get; set; }

    [MPKey(9), MP2Key(9)]
    public sbyte BirthDateTimeZone { get; set; }

    #endregion

    /// <summary>
    /// 计算 年龄
    /// </summary>
    [MPKey(10), MP2Key(10)]
    public byte? CalcAge { get; set; }

    [MPIgnore, MP2Ignore]
#if __HAVE_N_JSON__
    [N_JsonIgnore]
#endif
#if !__NOT_HAVE_S_JSON__
    [S_JsonIgnore]
#endif
    public string Age
    {
        get
        {
            byte value;
            if (CalcAge.HasValue) value = CalcAge.Value;
            else value = BirthDateHelper.CalcAge(this.GetBirthDate()?.DateTime);
            return BirthDateHelper.ToString(value);
        }
    }

    /// <summary>
    /// 所在地
    /// </summary>
    [MPKey(11), MP2Key(11)]
    public int? AreaId { get; set; }

    [MPKey(12), MP2Key(12)]
#if MVVM_VM
    [Reactive]
    public partial string? MicrosoftAccountEmail { get; set; }
#else
    public string? MicrosoftAccountEmail { get; set; }
#endif

    [MPKey(13), MP2Key(13)]
#if MVVM_VM
    [Reactive]
    public partial string? AppleAccountEmail { get; set; }
#else
    public string? AppleAccountEmail { get; set; }
#endif

    [MPKey(14), MP2Key(14)]
#if MVVM_VM
    [Reactive]
    public partial string? QQNickName { get; set; }
#else
    public string? QQNickName { get; set; }
#endif

    /// <summary>
    /// 通过快速登录获取的头像 Url
    /// </summary>
    [MPKey(15), MP2Key(15)]
#if MVVM_VM
    [Reactive]
    public partial Dictionary<ExternalLoginChannel, string>? AvatarUrl { get; set; }
#else
    public Dictionary<ExternalLoginChannel, string>? AvatarUrl { get; set; }
#endif

    /// <summary>
    /// 用户类型
    /// </summary>
    [MPKey(16), MP2Key(16)]
#if MVVM_VM
    [Reactive]
    public partial UserType UserType { get; set; }
#else
    public UserType UserType { get; set; }
#endif

    /// <summary>
    /// 下级所需经验
    /// </summary>
    [MPKey(17), MP2Key(17)]
#if MVVM_VM
    [Reactive]
    public partial uint NextExperience { get; set; }
#else
    public uint NextExperience { get; set; }
#endif

    /// <summary>
    /// 是否签到
    /// </summary>
    [MPKey(18), MP2Key(18)]
#if MVVM_VM
    [Reactive]
    public partial bool IsSignIn { get; set; }
#else
    public bool IsSignIn { get; set; }
#endif

    /// <summary>
    /// 手机号
    /// </summary>
    [MPKey(19), MP2Key(19)]
#if MVVM_VM
    [Reactive]
    public partial string? PhoneNumber { get; set; }
#else
    public string? PhoneNumber { get; set; }
#endif

    /// <summary>
    /// 个性签名
    /// </summary>
    [MPKey(20), MP2Key(20)]
#if MVVM_VM
    [Reactive]
    public partial string? PersonalizedSignature { get; set; }
#else
    public string? PersonalizedSignature { get; set; }
#endif

    /// <summary>
    /// 加速器 OpenId
    /// </summary>
    [MPKey(21), MP2Key(21)]
#if MVVM_VM
    [Reactive]
    public partial string? WattOpenId { get; set; }
#else
    public string? WattOpenId { get; set; }
#endif

    /// <summary>
    /// 邮箱地址
    /// </summary>
    [MPKey(22), MP2Key(22)]
#if MVVM_VM
    [Reactive]
    public partial string? Email { get; set; }
#else
    public string? Email { get; set; }
#endif

    /// <summary>
    /// 邮箱地址已确认
    /// </summary>
    [MPKey(23), MP2Key(23)]
#if MVVM_VM
    [Reactive]
    public partial bool EmailConfirmed { get; set; }
#else
    public bool EmailConfirmed { get; set; }
#endif

    /// <summary>
    /// 已设置密码
    /// </summary>
    [MPKey(24), MP2Key(24)]
#if MVVM_VM
    [Reactive]
    public partial bool HasPassword { get; set; }
#else
    public bool HasPassword { get; set; }
#endif

    [MPKey(25), MP2Key(25)]
#if MVVM_VM
    [Reactive]
    public partial string? AlipayNickName { get; set; }
#else
    public string? AlipayNickName { get; set; }
#endif

    [MPKey(26), MP2Key(26)]
#if MVVM_VM
    [Reactive]
    public partial string? WeixinNickName { get; set; }
#else
    public string? WeixinNickName { get; set; }
#endif
}

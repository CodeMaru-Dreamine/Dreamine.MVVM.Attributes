using System;

namespace Dreamine.MVVM.Attributes
{
    /// <summary>
    /// \if KO
    /// 필드를 속성 생성 대상으로 표시하는 특성입니다.
    /// \endif
    /// \if EN
    /// Marks a field as a property-generation target.
    /// \endif
    /// </summary>
    /// <remarks>
    /// \if KO
    /// 이 특성이 적용된 필드는 소스 생성기에 의해
    /// <c>INotifyPropertyChanged</c> 패턴을 따르는 프로퍼티 생성 대상으로 처리될 수 있습니다.
    /// <para>
    /// <see cref="PropertyName"/>을 지정하지 않으면 필드명을 기준으로
    /// 기본 명명 규칙이 적용됩니다.
    /// </para>
    /// \endif
    /// \if EN
    /// A source generator can process a field decorated with this attribute as a property-generation target
    /// that follows the <c>INotifyPropertyChanged</c> pattern.
    /// <para>
    /// When <see cref="PropertyName"/> is omitted, the default naming convention derives the property name from the field name.
    /// </para>
    /// \endif
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DreaminePropertyAttribute : Attribute
    {
        /// <summary>
        /// \if KO
        /// 생성될 프로퍼티 이름을 가져옵니다.
        /// \endif
        /// \if EN
        /// Gets the name of the property to generate.
        /// \endif
        /// </summary>
        /// <remarks>
        /// \if KO
        /// 값을 지정하지 않으면 필드명을 기준으로 자동 생성됩니다.
        /// \endif
        /// \if EN
        /// When omitted, the name is generated from the field name.
        /// \endif
        /// </remarks>
        public string? PropertyName { get; }

        /// <summary>
        /// \if KO
        /// <see cref="DreaminePropertyAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreaminePropertyAttribute"/> class.
        /// \endif
        /// </summary>
        /// <param name="propertyName">
        /// \if KO
        /// 명시적으로 지정할 프로퍼티 이름입니다. 지정하지 않으면 기본 명명 규칙이 적용됩니다.
        /// \endif
        /// \if EN
        /// The explicit property name, or <see langword="null"/> to use the default naming convention.
        /// \endif
        /// </param>
        public DreaminePropertyAttribute(string? propertyName = null)
        {
            PropertyName = propertyName;
        }
    }
}

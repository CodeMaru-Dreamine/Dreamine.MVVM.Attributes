using System;

namespace Dreamine.MVVM.Attributes
{
    /// <summary>
    /// \if KO
    /// 이벤트 연결 대상을 표시하는 특성입니다.
    /// \endif
    /// \if EN
    /// Marks a target whose events are connected by generated or framework code.
    /// \endif
    /// </summary>
    /// <remarks>
    /// \if KO
    /// 이 특성은 클래스 또는 필드에 적용되며,
    /// 소스 생성기 또는 프레임워크 로직에서 이벤트 관련 멤버를 식별하는 데 사용됩니다.
    /// <para>
    /// <see cref="PropertyName"/>이 지정되면 생성될 프로퍼티 이름으로 사용되고,
    /// 지정하지 않으면 기본 명명 규칙이 적용됩니다.
    /// </para>
    /// \endif
    /// \if EN
    /// This attribute can be applied to a class or field and is used by source generators or framework logic
    /// to identify event-related members.
    /// <para>
    /// When <see cref="PropertyName"/> is specified, it becomes the generated property name;
    /// otherwise, the default naming convention is used.
    /// </para>
    /// \endif
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DreamineEventAttribute : Attribute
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
        /// 값을 지정하지 않으면 필드명 또는 대상 이름을 기준으로 자동 생성됩니다.
        /// \endif
        /// \if EN
        /// When omitted, the name is generated from the field or target name.
        /// \endif
        /// </remarks>
        public string? PropertyName { get; }

        /// <summary>
        /// \if KO
        /// <see cref="DreamineEventAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreamineEventAttribute"/> class.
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
        public DreamineEventAttribute(string? propertyName = null)
        {
            PropertyName = propertyName;
        }
    }
}

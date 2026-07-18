using System;

namespace Dreamine.MVVM.Attributes
{
    /// <summary>
    /// \if KO
    /// ViewModel 필드를 Model 프로퍼티에 위임되는 프로퍼티로 생성하도록 지정하는 특성입니다.
    /// \endif
    /// \if EN
    /// Marks a ViewModel field for generation as a property delegated to a model property.
    /// \endif
    /// </summary>
    /// <remarks>
    /// \if KO
    /// 이 특성이 필드에 적용되면 소스 생성기는 해당 필드를 기반으로
    /// Model의 멤버에 접근하는 프로퍼티를 생성할 수 있습니다.
    /// <para>
    /// <see cref="ModelPropertyName"/>을 지정하지 않으면 필드명을 기준으로
    /// 기본 명명 규칙이 적용됩니다.
    /// </para>
    /// \endif
    /// \if EN
    /// When this attribute is applied to a field, the source generator can create a property that accesses a member of the model.
    /// <para>
    /// When <see cref="ModelPropertyName"/> is omitted, the default naming convention derives the model property name from the field name.
    /// </para>
    /// \endif
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class DreamineModelPropertyAttribute : Attribute
    {
        /// <summary>
        /// \if KO
        /// 연결할 Model 프로퍼티 이름을 가져옵니다.
        /// \endif
        /// \if EN
        /// Gets the name of the model property to connect.
        /// \endif
        /// </summary>
        /// <remarks>
        /// \if KO
        /// 값을 지정하지 않으면 필드명을 기반으로 자동 결정됩니다.
        /// \endif
        /// \if EN
        /// When omitted, the name is determined automatically from the field name.
        /// \endif
        /// </remarks>
        public string? ModelPropertyName { get; }

        /// <summary>
        /// \if KO
        /// Model 프로퍼티 이름을 명시하지 않고
        /// <see cref="DreamineModelPropertyAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreamineModelPropertyAttribute"/> class without an explicit model property name.
        /// \endif
        /// </summary>
        public DreamineModelPropertyAttribute()
        {
        }

        /// <summary>
        /// \if KO
        /// 지정한 Model 프로퍼티 이름으로
        /// <see cref="DreamineModelPropertyAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreamineModelPropertyAttribute"/> class with the specified model property name.
        /// \endif
        /// </summary>
        /// <param name="modelPropertyName">
        /// \if KO
        /// 연결할 Model 프로퍼티 이름입니다.
        /// \endif
        /// \if EN
        /// The name of the model property to connect.
        /// \endif
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <paramref name="modelPropertyName"/>가 null인 경우 발생합니다.
        /// \endif
        /// \if EN
        /// Thrown when <paramref name="modelPropertyName"/> is <see langword="null"/>.
        /// \endif
        /// </exception>
        public DreamineModelPropertyAttribute(string modelPropertyName)
        {
            ModelPropertyName = modelPropertyName ?? throw new ArgumentNullException(nameof(modelPropertyName));
        }
    }
}

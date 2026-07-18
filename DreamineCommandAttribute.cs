using System;

namespace Dreamine.MVVM.Attributes
{
    /// <summary>
    /// \if KO
    /// 메서드를 커맨드 생성 대상으로 표시하는 특성입니다.
    /// \endif
    /// \if EN
    /// Marks a method as a command-generation target.
    /// \endif
    /// </summary>
    /// <remarks>
    /// \if KO
    /// 대상 메서드가 지정되지 않으면 이 특성이 적용된 메서드를 직접 실행하는 커맨드를 생성합니다.
    /// 대상 메서드가 지정되면 <see cref="TargetMethod"/>를 호출하는 forwarding command를 생성하며,
    /// 필요 시 반환값을 <see cref="BindTo"/>에 지정한 프로퍼티에 자동 대입합니다.
    /// <para>예: <c>Event.ReadmeClick</c>, <c>Service.Load</c>, <c>Foo</c></para>
    /// <para>
    /// 이 특성은 소스 생성기와 함께 사용되며, 대상 메서드를 선언한 ViewModel 메서드는
    /// partial 메서드로 유지하는 것을 권장합니다.
    /// </para>
    /// \endif
    /// \if EN
    /// When no target method is specified, the generated command directly executes the method decorated with this attribute.
    /// When a target method is specified, a forwarding command invokes <see cref="TargetMethod"/> and can assign its return value
    /// to the property identified by <see cref="BindTo"/>.
    /// <para>Examples: <c>Event.ReadmeClick</c>, <c>Service.Load</c>, and <c>Foo</c>.</para>
    /// <para>
    /// This attribute is intended for use with the source generator. A ViewModel method targeted by the generated command
    /// should remain a partial method.
    /// </para>
    /// \endif
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class DreamineCommandAttribute : Attribute
    {
        /// <summary>
        /// \if KO
        /// 호출할 대상 메서드 경로를 가져옵니다.
        /// \endif
        /// \if EN
        /// Gets the path of the target method to invoke.
        /// \endif
        /// </summary>
        public string? TargetMethod { get; }

        /// <summary>
        /// \if KO
        /// 대상 메서드의 반환값을 자동 대입할 프로퍼티 이름을 가져오거나 설정합니다.
        /// \endif
        /// \if EN
        /// Gets or sets the name of the property that receives the target method's return value.
        /// \endif
        /// </summary>
        /// <remarks>
        /// \if KO
        /// 이 값이 지정되면 생성된 커맨드는 대상 메서드의 반환값을 해당 프로퍼티에 대입합니다.
        /// \endif
        /// \if EN
        /// When specified, the generated command assigns the target method's return value to this property.
        /// \endif
        /// </remarks>
        public string? BindTo { get; set; }

        /// <summary>
        /// \if KO
        /// 생성될 커맨드 프로퍼티 이름을 가져오거나 설정합니다.
        /// \endif
        /// \if EN
        /// Gets or sets the name of the command property to generate.
        /// \endif
        /// </summary>
        /// <remarks>
        /// \if KO
        /// 지정하지 않으면 기본적으로 "{메서드명}Command" 형식이 사용됩니다.
        /// \endif
        /// \if EN
        /// When omitted, the default <c>{MethodName}Command</c> naming convention is used.
        /// \endif
        /// </remarks>
        public string? CommandName { get; set; }

        /// <summary>
        /// \if KO
        /// 실행 가능 여부를 판단하는 메서드 이름을 가져오거나 설정합니다.
        /// \endif
        /// \if EN
        /// Gets or sets the name of the method that determines whether the command can execute.
        /// \endif
        /// </summary>
        /// <remarks>
        /// \if KO
        /// 지정하면 생성된 커맨드의 <c>CanExecute</c>가 해당 메서드를 호출합니다.
        /// 반드시 <c>bool</c> 반환형이며 매개변수 없는 메서드여야 합니다.
        /// 예: <c>[DreamineCommand(CanExecute = nameof(CanSave))]</c>
        /// 지정하지 않으면 항상 <c>true</c>를 반환합니다.
        /// \endif
        /// \if EN
        /// When specified, the generated command calls this method from <c>CanExecute</c>.
        /// The method must be parameterless and return <c>bool</c>.
        /// Example: <c>[DreamineCommand(CanExecute = nameof(CanSave))]</c>.
        /// When omitted, <c>CanExecute</c> always returns <c>true</c>.
        /// \endif
        /// </remarks>
        public string? CanExecute { get; set; }

        /// <summary>
        /// \if KO
        /// <see cref="DreamineCommandAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreamineCommandAttribute"/> class.
        /// \endif
        /// </summary>
        public DreamineCommandAttribute()
        {
        }

        /// <summary>
        /// \if KO
        /// <see cref="DreamineCommandAttribute"/> 클래스의 새 인스턴스를 초기화합니다.
        /// \endif
        /// \if EN
        /// Initializes a new instance of the <see cref="DreamineCommandAttribute"/> class for a target method.
        /// \endif
        /// </summary>
        /// <param name="targetMethod">
        /// \if KO
        /// 호출할 대상 메서드 경로입니다.
        /// \endif
        /// \if EN
        /// The path of the target method to invoke.
        /// \endif
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <paramref name="targetMethod"/>가 <see langword="null"/>인 경우 발생합니다.
        /// \endif
        /// \if EN
        /// Thrown when <paramref name="targetMethod"/> is <see langword="null"/>.
        /// \endif
        /// </exception>
        public DreamineCommandAttribute(string targetMethod)
        {
            TargetMethod = targetMethod ?? throw new ArgumentNullException(nameof(targetMethod));
        }
    }
}

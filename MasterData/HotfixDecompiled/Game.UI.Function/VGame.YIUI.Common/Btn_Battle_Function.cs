namespace VGame.YIUI.Common
{
	public sealed class Btn_Battle_Function : Btn_Battle_FunctionBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetClickAction(UnityAction cliclBack)
		{
			((UnityEventBase)(((Button)(((Btn_Battle_FunctionBase)(this)).u_ComClickUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_FunctionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(cliclBack));
		}
	}
}

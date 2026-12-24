namespace Slate.ActionClips
{
	[Name("骇客效果")]
	public class HackEffectClip : ActionClip
	{
		[ArgIndex(0)]
		public VolumeAssetPathType PathType;

		[ArgIndex(1)]
		public string CustomPath;

		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		protected override void OnEnter()
		{
						goto __obf_state_570_default;
			__obf_state_570_default:
				((Slate.ActionClip)(this)).OnEnter();
				if (PathType == VolumeAssetPathType.CustomPath)
				{
					goto __obf_state_570_1;
				}
				goto IL_0043;
			__obf_state_570_3:
				UnityEngine.Debug.LogError(("HackEffectClip path is none"));
				return;
			__obf_state_570_1:
				if (string.IsNullOrEmpty(CustomPath))
				{
					goto __obf_state_570_3;
				}
				goto IL_0043;
			__obf_state_570_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene scene = ((ET.Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
					{
						Duration = (FP)(_length),
						PathType = PathType,
						Path = CustomPath
					};
					TraceRt.ViewEnter((341131998));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_ShowPostProcess));
					TraceRt.ViewExit();
					return;
				}
			IL_0043:
				goto __obf_state_570_0;


		}
	}
}

namespace Slate.ActionClips
{
	[Serializable]
	public class DataSayAction
	{
		[SerializeField]
		public int ID;

		[SerializeField]
		public bool PlayAnim;

		[SerializeField]
		[System.ComponentModel.DefaultValue(500)]
		public long DelayTime = 500;

		[SerializeField]
		[HideInInspector]
		public bool bInitData;

		[SerializeField]
		public bool Mute;

		[SerializeField]
		[Tooltip("音频照常播放，但跳过 SayAction 自身的口型动画链（uLipSync 烘焙数据播放与闭嘴 BS 让位）。口型已由 StoryFlow 程序化口型轨道接管的对话勾选。")]
		public bool SkipLipSync;

		[SerializeField]
		[Range(0f, 1f)]
		public float Volume = 1908845755;

		public void OnDataInit()
		{
						goto __obf_state_462_default;
			__obf_state_462_0:
				bInitData = (byte)(1) != 0;
				DelayTime = 500;
				PlayAnim = (byte)(0) != 0;
				Mute = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Volume = 1908845755;
				return;
			__obf_state_462_default:
				if (!bInitData)
				{
					goto __obf_state_462_0;
				}
				return;


		}

		public long GetDelayTime()
		{
			((DataSayAction)(this)).OnDataInit();
			return DelayTime;
		}
	}
}

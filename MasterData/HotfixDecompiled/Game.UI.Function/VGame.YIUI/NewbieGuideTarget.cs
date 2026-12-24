namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class NewbieGuideTarget : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("唯一标识，引导配置通过该 Key 引用本目标；同一 Key 全局唯一")]
		private string m_Key;

		private RectTransform _rect;

		public string Key => m_Key;

		public RectTransform Rect
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _rect = ((UnityEngine.Component)(this)).transform as RectTransform;
					case 1:
						return _rect;
					}
					num = ((!(UnityEngine.Object)(_rect) != (UnityEngine.Object)(null)) ? 2 : 1);
				}
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}

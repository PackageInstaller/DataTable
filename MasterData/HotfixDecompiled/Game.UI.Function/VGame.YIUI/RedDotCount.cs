namespace VGame.YIUI
{
	public class RedDotCount : RedDotBase
	{
		[SerializeField]
		private TextMeshProUGUI m_Text;

		public override void SetActive(bool active)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				GameObject gameObject2 = ((UnityEngine.Component)(this)).gameObject;
				if ((object)gameObject2 == null)
				{
					gameObject = gameObject2;
					num = 1;
				}
				else
				{
					gameObject = gameObject2;
					num = 2;
				}
			}
		}

		public override void SetCount(int count)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(m_Text)).text = (string)(count.ToString());
					return;
				}
				if ((UnityEngine.Object)(m_Text))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}

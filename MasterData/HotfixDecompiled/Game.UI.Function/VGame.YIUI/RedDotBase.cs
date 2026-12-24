namespace VGame.YIUI
{
	public class RedDotBase : MonoBehaviour, IRedDot
	{
		public virtual void SetActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public virtual void SetCount(int count)
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((count > 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public virtual void SetExtra(string extra)
		{
		}
	}
}

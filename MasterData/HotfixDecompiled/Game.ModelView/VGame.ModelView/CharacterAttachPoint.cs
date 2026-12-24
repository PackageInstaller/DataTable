namespace VGame.ModelView
{
	public class CharacterAttachPoint : MonoBehaviour
	{
		public CharacterAttachManager.PointType PointType = (CharacterAttachManager.PointType)(1);

		private GameObject m_PointRoot;

		private bool m_IsShowRoot;

		public void ShowPoint(bool isShow)
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((isShow ? ((byte)1) : ((byte)0))) != 0);
			m_IsShowRoot = isShow;
		}
	}
}

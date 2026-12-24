namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextModificationGroup : MonoBehaviour
	{
		[SerializeField]
		private GameObject source;

		public void SetActive(bool isActive)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(source))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(source)).SetActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void Awake()
		{
		}

		public void UpdateModification(List<PassiveSkill> modificationSource, List<GameObject> newObjList)
		{
		}
	}
}

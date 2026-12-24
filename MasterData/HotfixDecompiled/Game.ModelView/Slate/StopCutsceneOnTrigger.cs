namespace Slate
{
	[AddComponentMenu("SLATE/Stop Cutscene On Trigger")]
	public class StopCutsceneOnTrigger : MonoBehaviour
	{
		public Cutscene cutscene;

		public bool checkSpecificTagOnly = (byte)(1) != 0;

		public string tagName = "Player";

		public Cutscene.StopMode stopMode;

		private void OnTriggerEnter(Collider other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (checkSpecificTagOnly)
					{
						num = 2;
						break;
					}
					goto IL_0080;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(other)).gameObject)).tag != tagName)
					{
						return;
					}
					goto IL_0080;
				case 0:
					UnityEngine.Debug.LogError(("Cutscene is not provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 2:
					if (!string.IsNullOrEmpty(tagName))
					{
						num = 1;
						break;
					}
					goto IL_0080;
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 0 : 4);
					break;
				case 5:
					{
						((Behaviour)(this)).enabled = (((byte)(0))) != 0;
						((Cutscene)(cutscene)).Stop((Cutscene.StopMode)((int)stopMode));
						return;
					}
					IL_0080:
					num = 5;
					break;
				}
			}
		}

		private void Reset()
		{
			((Collider)(Slate.UnityObjectUtility.GetAddComponent<BoxCollider>((GameObject)(((UnityEngine.Component)(this)).gameObject)))).isTrigger = (((byte)(1))) != 0;
		}
	}
}

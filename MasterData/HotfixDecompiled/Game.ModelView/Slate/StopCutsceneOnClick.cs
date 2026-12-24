namespace Slate
{
	[AddComponentMenu("SLATE/Stop Cutscene On Click")]
	public class StopCutsceneOnClick : MonoBehaviour
	{
		public Cutscene cutscene;

		public Cutscene.StopMode stopMode;

		private void OnMouseDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.LogError(("Cutscene is not provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					((Cutscene)(cutscene)).Stop((Cutscene.StopMode)((int)stopMode));
					return;
				}
			}
		}

		private void Reset()
		{
			Slate.UnityObjectUtility.GetAddComponent<Collider>((GameObject)(((UnityEngine.Component)(this)).gameObject));
		}
	}
}

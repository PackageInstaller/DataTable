namespace VGame.YIUI.Phone
{
	public class PhonePanelGlass : MonoBehaviour
	{
		private Material material;

		private Vector3 flowLightPosWS = Vector3.zero;

		private void Start()
		{
			material = ((Graphic)(((UnityEngine.Component)(this)).GetComponent<Image>())).material;
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					flowLightPosWS = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
					((Material)(material)).SetVector((string)("_FlowLightPosWS"), ((Vector4)(((Transform)(((UnityEngine.Component)(this)).transform)).position)));
					return;
				}
				if ((flowLightPosWS) != (((Transform)(((UnityEngine.Component)(this)).transform)).position))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}

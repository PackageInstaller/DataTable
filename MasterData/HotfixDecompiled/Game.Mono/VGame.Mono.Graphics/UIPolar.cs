namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class UIPolar : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float polarSpeed;

		public bool enable;

		private Material material;

		private float polarSpeedOld;

		public const string f_polarSpeed = "_Progress";

		private void OnEnable()
		{
			Image image = ((UnityEngine.Component)(this)).GetComponent<Image>();
			material = ((Graphic)(image)).material;
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIPolar)(this)).SetPolarSpeed((polarSpeed));
					return;
				}
				if (enable)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetPolarSpeed(float speed)
		{
			int num = 0;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					if (!Mathf.Approximately((speed), (polarSpeedOld)))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					polarSpeedOld = speed;
					Material material2 = this.material;
					if ((object)material2 == null)
					{
						material = material2;
						num = 2;
					}
					else
					{
						material = material2;
						num = 3;
					}
					break;
				}
				case 3:
					((Material)(material)).SetFloat((string)("_Progress"), (polarSpeedOld));
					return;
				}
			}
		}
	}
}

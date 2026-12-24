namespace ShinySSRR
{
	[ExecuteAlways]
	public class ShinyTansparentSupport : MonoBehaviour
	{
		public Renderer theRenderer;

		public void OnEnable()
		{
						goto __obf_state_69_default;
			__obf_state_69_default:
				if ((UnityEngine.Object)(theRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_69_2;
				}
				goto IL_0022;
			__obf_state_69_2:
				theRenderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				goto IL_0022;
			__obf_state_69_0:
				{
					global::ShinySSRR.ShinySSRR.RegisterTransparentSupport((ShinyTansparentSupport)(this));
					return;
				}
			IL_0022:
				goto __obf_state_69_0;


		}

		public void OnDisable()
		{
			global::ShinySSRR.ShinySSRR.UnregisterTransparentSupport((ShinyTansparentSupport)(this));
		}
	}
}

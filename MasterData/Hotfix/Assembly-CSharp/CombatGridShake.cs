using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class CombatGridShake : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BPFGAEKNIGN
	{
		public float alpha;

		public CombatGridShake _003C_003E4__this;

		internal void NDHDLGNFGBH(float x)
		{
			alpha = x;
		}

		internal float BACKFAMDKEK()
		{
			return alpha;
		}

		internal void OGCFLOGLKED()
		{
			_003C_003E4__this.FKFHDCDGCHC.SetColor(LGJHFIFBAFC, new Color(_003C_003E4__this.BLMAFFBDHGI.r, _003C_003E4__this.BLMAFFBDHGI.g, _003C_003E4__this.BLMAFFBDHGI.b, alpha));
		}

		public BPFGAEKNIGN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Material FKFHDCDGCHC;

	private static int LGJHFIFBAFC = Shader.PropertyToID("_TintColor");

	private Color BLMAFFBDHGI;

	private bool ACGENNOBIBO;

	public float expandTime = 1f;

	public float maxAlpha = 1f;

	public float minAlpha;

	private void HCNACLAIJAB()
	{
		if (!ACGENNOBIBO)
		{
			TryGetComponent<MeshRenderer>(out var component);
			FKFHDCDGCHC = component.material;
			BLMAFFBDHGI = FKFHDCDGCHC.GetColor(LGJHFIFBAFC);
			ACGENNOBIBO = true;
		}
	}

	private void OnEnable()
	{
		MIBFJFCIHMC();
	}

	public void MIBFJFCIHMC()
	{
		BPFGAEKNIGN CS_0024_003C_003E8__locals9 = new BPFGAEKNIGN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		HCNACLAIJAB();
		CS_0024_003C_003E8__locals9.alpha = maxAlpha;
		DOTween.To(() => CS_0024_003C_003E8__locals9.alpha, (float x) =>
		{
			CS_0024_003C_003E8__locals9.alpha = x;
		}, minAlpha, expandTime).SetLoops(-1, LoopType.Yoyo).OnUpdate(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.FKFHDCDGCHC.SetColor(LGJHFIFBAFC, new Color(CS_0024_003C_003E8__locals9._003C_003E4__this.BLMAFFBDHGI.r, CS_0024_003C_003E8__locals9._003C_003E4__this.BLMAFFBDHGI.g, CS_0024_003C_003E8__locals9._003C_003E4__this.BLMAFFBDHGI.b, CS_0024_003C_003E8__locals9.alpha));
		});
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}

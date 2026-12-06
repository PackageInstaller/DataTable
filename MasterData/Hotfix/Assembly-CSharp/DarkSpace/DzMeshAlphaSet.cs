using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DarkSpace;

public class DzMeshAlphaSet : GF2MonoBaseComp
{
	private static readonly int GOAAAPAJNML = Shader.PropertyToID("_AdditionalAlpha");

	[SerializeField]
	private List<MeshRenderer> _meshRenderers;

	[SerializeField]
	private float initAlpha = 1f;

	private float NCAKKBGLALN = 1f;

	private TweenerCore<float, float, FloatOptions> HEOFCONBIPM;

	public float IBLKPIDDIFJ
	{
		get
		{
			return NCAKKBGLALN;
		}
		set
		{
			if (_meshRenderers == null)
			{
				return;
			}
			foreach (MeshRenderer meshRenderer in _meshRenderers)
			{
				if (null == meshRenderer)
				{
					continue;
				}
				Material[] materials = meshRenderer.materials;
				if (materials != null)
				{
					Material[] array = materials;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].SetFloat(GOAAAPAJNML, value);
					}
				}
			}
			NCAKKBGLALN = value;
		}
	}

	[CompilerGenerated]
	private void KBMJOLIOIOG(float MDLJCPCEJCM)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ % -57 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void Reset()
	{
		IBLKPIDDIFJ = initAlpha;
		HEOFCONBIPM?.Kill();
	}

	[CompilerGenerated]
	private float LPHELCIHDPN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}

	public void APDDJBDOJNI(float JCECOLIPJCB, float LMPKNNDBFFF)
	{
		HEOFCONBIPM?.Kill();
		HEOFCONBIPM = DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		}, (float MDLJCPCEJCM) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ % -57 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}, JCECOLIPJCB, LMPKNNDBFFF).SetTarget(this);
	}

	private void Awake()
	{
		_meshRenderers = new List<MeshRenderer>();
		GetComponents(_meshRenderers);
		IBLKPIDDIFJ = initAlpha;
	}

	[CompilerGenerated]
	private float DKBCDFIEFDO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}

	public void APDDJBDOJNI(float CONEILLICCH, float JCECOLIPJCB, float LMPKNNDBFFF)
	{
		IBLKPIDDIFJ = CONEILLICCH;
		HEOFCONBIPM?.Kill();
		HEOFCONBIPM = DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		}, (float MDLJCPCEJCM) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ % -57 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}, JCECOLIPJCB, LMPKNNDBFFF).SetTarget(this);
	}

	private void OnDestroy()
	{
		Reset();
	}

	[CompilerGenerated]
	private void GKCFKKJBECM(float MDLJCPCEJCM)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ % -57 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}

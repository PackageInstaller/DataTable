using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CustomLive2d;

public class CustomLive2dMaskController : MonoBehaviour, GJGBLCFPDPB, NPIFGPOMPOA, CAKKIBNOMFF
{
	private struct DMKFGJAICNE
	{
		public CustomLive2dRender[] GOIOPMDHAJD;

		public List<CustomLive2dRender> BOBMLGGPGJG;
	}

	private class KMHBIKKKEOA
	{
		public List<DMKFGJAICNE> LDLNLDKLPCA = new List<DMKFGJAICNE>();

		public void LDLOOKIHCMO(CustomLive2dDrawable LGLCLKBNAAM, CustomLive2dDrawable[] FOOAEEBOOBK)
		{
			for (int i = 0; i < LDLNLDKLPCA.Count; i++)
			{
				bool flag = LDLNLDKLPCA.get_Item(i).GOIOPMDHAJD.Length == FOOAEEBOOBK.Length;
				if (!flag)
				{
					continue;
				}
				for (int j = 0; j < LDLNLDKLPCA.get_Item(i).GOIOPMDHAJD.Length; j++)
				{
					if (LDLNLDKLPCA.get_Item(i).GOIOPMDHAJD[j] != FOOAEEBOOBK[j].GetComponent<CustomLive2dRender>())
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					LDLNLDKLPCA.get_Item(i).BOBMLGGPGJG.Add(LGLCLKBNAAM.GetComponent<CustomLive2dRender>());
					return;
				}
			}
			CustomLive2dRender[] array = new CustomLive2dRender[FOOAEEBOOBK.Length];
			for (int k = 0; k < FOOAEEBOOBK.Length; k++)
			{
				array[k] = FOOAEEBOOBK[k].GetComponent<CustomLive2dRender>();
			}
			LDLNLDKLPCA.Add(new DMKFGJAICNE
			{
				GOIOPMDHAJD = array,
				BOBMLGGPGJG = new List<CustomLive2dRender> { LGLCLKBNAAM.GetComponent<CustomLive2dRender>() }
			});
		}
	}

	[CompilerGenerated]
	private sealed class LLIHEAIGJMA
	{
		public string mask;

		internal bool BEJMEDHKBHH(CustomLive2dDrawable s)
		{
			return s.name == mask;
		}

		public LLIHEAIGJMA()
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

	[SerializeField]
	public CustomLive2dMaskTexture _maskTexture;

	[CompilerGenerated]
	private KLBOOAJFEGD[] HKHMIJEGLGJ__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public CustomLive2dMaskTexture KIGFKKONIBP
	{
		get
		{
			if (_maskTexture == null)
			{
				if (Application.isPlaying)
				{
					if (AdvEngineController.IMEHFOJFKKB == null)
					{
						_maskTexture = CustomLive2dMaskTexture.GlobalMaskTexture;
					}
					else
					{
						_maskTexture = global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().HAGDABKHDIN;
					}
				}
				else
				{
					_maskTexture = CustomLive2dMaskTexture.GlobalMaskTexture;
				}
			}
			return _maskTexture;
		}
		set
		{
			if (!(value == _maskTexture))
			{
				_maskTexture = value;
			}
		}
	}

	private KLBOOAJFEGD[] AAAHAGPGAED
	{
		[CompilerGenerated]
		get
		{
			return HKHMIJEGLGJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HKHMIJEGLGJ__BackingField = value;
		}
	}

	private bool BDGLKBMEJDB => AAAHAGPGAED != null;

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => EBAALPIFLFI.OEODGDHIBGG;

	public bool CHNIADMGAJM => true;

	private int ICGPNMGFNNP()
	{
		MHFELNFCEPF();
		return AAAHAGPGAED.Length;
	}

	int GJGBLCFPDPB.KAHMJOIKLON()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ICGPNMGFNNP
		return this.ICGPNMGFNNP();
	}

	public CustomLive2dMaskController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void MHFELNFCEPF()
	{
		if (!BDGLKBMEJDB)
		{
			HIKPKEJGLDM();
		}
	}

	private void LateUpdate()
	{
		_ = PFPLDNCNEGB;
		IFEOEGOLKAI();
	}

	private void BDGMFGGIEIP(CommandBuffer EJAPKFKLGAL)
	{
		for (int i = 0; i < AAAHAGPGAED.Length; i++)
		{
			AAAHAGPGAED[i].KNBGDEAFGPH(EJAPKFKLGAL);
		}
	}

	void NPIFGPOMPOA.KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BDGMFGGIEIP
		this.BDGMFGGIEIP(EJAPKFKLGAL);
	}

	private void JBEHMEDGPAH(BLGNPFKCDEM[] IMBDBDFDNLH)
	{
		for (int i = 0; i < AAAHAGPGAED.Length; i++)
		{
			AAAHAGPGAED[i].ECJJLNGFKAL(IMBDBDFDNLH[i]);
		}
	}

	void GJGBLCFPDPB.KEJJGEPFKKH(BLGNPFKCDEM[] IMBDBDFDNLH)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JBEHMEDGPAH
		this.JBEHMEDGPAH(IMBDBDFDNLH);
	}

	private void OnDestroy()
	{
		if (!(KIGFKKONIBP == null))
		{
			KIGFKKONIBP.GHIJELLBCPD(this);
		}
	}

	public void IFEOEGOLKAI()
	{
		if (enabled && BDGLKBMEJDB)
		{
			for (int i = 0; i < AAAHAGPGAED.Length; i++)
			{
				AAAHAGPGAED[i].Update();
			}
		}
	}

	private void Start()
	{
		MHFELNFCEPF();
		if (!(KIGFKKONIBP == null))
		{
			KIGFKKONIBP.MAHFNHPAOED(this);
		}
	}

	private void HIKPKEJGLDM()
	{
		CustomLive2dDrawable[] componentsInChildren = GetComponentsInChildren<CustomLive2dDrawable>();
		KMHBIKKKEOA kMHBIKKKEOA = new KMHBIKKKEOA();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!componentsInChildren[i].IsMasked)
			{
				continue;
			}
			string[] array = Array.FindAll(componentsInChildren[i].Masks, (string mask) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			if (array.Length == 0)
			{
				continue;
			}
			List<CustomLive2dDrawable> list = new List<CustomLive2dDrawable>();
			string[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				LLIHEAIGJMA CS_0024_003C_003E8__locals2 = new LLIHEAIGJMA();
				CS_0024_003C_003E8__locals2.mask = array2[num];
				CustomLive2dDrawable[] collection = Array.FindAll(componentsInChildren, (CustomLive2dDrawable s) => s.name == CS_0024_003C_003E8__locals2.mask);
				list.AddRange(collection);
			}
			kMHBIKKKEOA.LDLOOKIHCMO(componentsInChildren[i], list.ToArray());
		}
		AAAHAGPGAED = new KLBOOAJFEGD[kMHBIKKKEOA.LDLNLDKLPCA.Count];
		for (int num2 = 0; num2 < AAAHAGPGAED.Length; num2++)
		{
			CINEGBNCGNH[] array3 = new CINEGBNCGNH[kMHBIKKKEOA.LDLNLDKLPCA.get_Item(num2).GOIOPMDHAJD.Length];
			for (int num3 = 0; num3 < array3.Length; num3++)
			{
				array3[num3] = new CINEGBNCGNH().FPKMHKKHJNA(kMHBIKKKEOA.LDLNLDKLPCA.get_Item(num2).GOIOPMDHAJD[num3]);
			}
			AAAHAGPGAED[num2] = new KLBOOAJFEGD().PICAHDPAOGD(array3).MHPFMFKFPIC(kMHBIKKKEOA.LDLNLDKLPCA.get_Item(num2).BOBMLGGPGJG.ToArray()).IDKJKCOJCHG(KIGFKKONIBP);
		}
	}
}

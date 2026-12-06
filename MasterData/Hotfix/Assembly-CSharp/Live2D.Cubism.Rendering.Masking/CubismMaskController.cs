using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking;

[ExecuteInEditMode]
[NLAINGLDMNF]
public sealed class CubismMaskController : MonoBehaviour, NHLONLBJELL, FEPHOHAPFGL, KKAGGKILCDO, MFIGAOFMPGC
{
	private struct DMHONBHAHDM
	{
		public CubismRenderer[] GOIOPMDHAJD;

		public List<CubismRenderer> BOBMLGGPGJG;
	}

	private class CNGMJOAOHPG
	{
		public List<DMHONBHAHDM> LDLNLDKLPCA = new List<DMHONBHAHDM>();

		public void LDLOOKIHCMO(CubismDrawable LGLCLKBNAAM, CubismDrawable[] FOOAEEBOOBK)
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
					if (LDLNLDKLPCA.get_Item(i).GOIOPMDHAJD[j] != FOOAEEBOOBK[j].GetComponent<CubismRenderer>())
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					LDLNLDKLPCA.get_Item(i).BOBMLGGPGJG.Add(LGLCLKBNAAM.GetComponent<CubismRenderer>());
					return;
				}
			}
			CubismRenderer[] array = new CubismRenderer[FOOAEEBOOBK.Length];
			for (int k = 0; k < FOOAEEBOOBK.Length; k++)
			{
				array[k] = FOOAEEBOOBK[k].GetComponent<CubismRenderer>();
			}
			LDLNLDKLPCA.Add(new DMHONBHAHDM
			{
				GOIOPMDHAJD = array,
				BOBMLGGPGJG = new List<CubismRenderer> { LGLCLKBNAAM.GetComponent<CubismRenderer>() }
			});
		}
	}

	[HideInInspector]
	[SerializeField]
	private CubismMaskTexture _maskTexture;

	[CompilerGenerated]
	private JBBPDFMNABI[] HKHMIJEGLGJ__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public CubismMaskTexture KIGFKKONIBP
	{
		get
		{
			if (_maskTexture == null)
			{
				if (Application.isPlaying)
				{
					if (AdvEngineController.IMEHFOJFKKB == null)
					{
						_maskTexture = CubismMaskTexture.GlobalMaskTexture;
					}
					else
					{
						_maskTexture = AdvEngineController.IMEHFOJFKKB.JKMJLEEHILA;
					}
				}
				else
				{
					_maskTexture = CubismMaskTexture.GlobalMaskTexture;
				}
			}
			return _maskTexture;
		}
		set
		{
			if (!(value == _maskTexture))
			{
				_maskTexture = value;
				OnDestroy();
				Start();
			}
		}
	}

	private JBBPDFMNABI[] AAAHAGPGAED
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

	public int FHLFFMNNOAP => GLLHDGPCJGC.OEODGDHIBGG;

	public bool CHNIADMGAJM => true;

	public int MNNDECMOKMC => FHLFFMNNOAP;

	public void BPHKHLIPFPP()
	{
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

	private void MHFELNFCEPF()
	{
		if (!BDGLKBMEJDB)
		{
			HIKPKEJGLDM();
		}
	}

	public void OAGPFHBGKLJ()
	{
		if (!(KIGFKKONIBP == null))
		{
			KIGFKKONIBP.MAHFNHPAOED(this);
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		}
	}

	public CubismRenderer[] EFPKFNOEMJP()
	{
		List<CubismRenderer> list = new List<CubismRenderer>();
		for (int i = 0; i < AAAHAGPGAED.Length; i++)
		{
			list.AddRange(AAAHAGPGAED[i].BOBMLGGPGJG.ToList());
		}
		return list.ToArray();
	}

	public CubismMaskController()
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

	public void EADLCGFOODK()
	{
		_ = _maskTexture == null;
		if (!BDGLKBMEJDB)
		{
			HIKPKEJGLDM();
		}
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	private void Start()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !(KIGFKKONIBP == null))
		{
			KIGFKKONIBP.MAHFNHPAOED(this);
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		}
	}

	private void NCEMGNONOGA(CBKOCBNOIIN[] IMBDBDFDNLH)
	{
		for (int i = 0; i < AAAHAGPGAED.Length; i++)
		{
			AAAHAGPGAED[i].ECJJLNGFKAL(IMBDBDFDNLH[i]);
		}
	}

	void NHLONLBJELL.KEJJGEPFKKH(CBKOCBNOIIN[] IMBDBDFDNLH)
	{
		//ILSpy generated this explicit interface implementation from .override directive in NCEMGNONOGA
		this.NCEMGNONOGA(IMBDBDFDNLH);
	}

	private void HEOCPHODEIM(CommandBuffer EJAPKFKLGAL)
	{
		for (int i = 0; i < AAAHAGPGAED.Length; i++)
		{
			AAAHAGPGAED[i].KNBGDEAFGPH(EJAPKFKLGAL);
		}
	}

	void FEPHOHAPFGL.KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		//ILSpy generated this explicit interface implementation from .override directive in HEOCPHODEIM
		this.HEOCPHODEIM(EJAPKFKLGAL);
	}

	private int JPNHCEHAAON()
	{
		MHFELNFCEPF();
		return AAAHAGPGAED.Length;
	}

	int NHLONLBJELL.KAHMJOIKLON()
	{
		//ILSpy generated this explicit interface implementation from .override directive in JPNHCEHAAON
		return this.JPNHCEHAAON();
	}

	private void LateUpdate()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	private void HIKPKEJGLDM()
	{
		CubismModel cubismModel = this.EJMBEPBDDBH();
		if (cubismModel == null)
		{
			Debug.LogError(gameObject.name + " has no cubism model");
			return;
		}
		CubismDrawable[] array = cubismModel.IEDCKKJPOEK;
		CNGMJOAOHPG cNGMJOAOHPG = new CNGMJOAOHPG();
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].MCJBFOBBBLL)
				{
					continue;
				}
				CubismDrawable[] array2 = Array.FindAll(array[i].GOIOPMDHAJD, (CubismDrawable mask) =>
				{
					//IL_0004: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0006: Stack underflow*/ != -63)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				});
				if (array2.Length != 0)
				{
					cNGMJOAOHPG.LDLOOKIHCMO(array[i], array2);
				}
			}
		}
		AAAHAGPGAED = new JBBPDFMNABI[cNGMJOAOHPG.LDLNLDKLPCA.Count];
		for (int num = 0; num < AAAHAGPGAED.Length; num++)
		{
			HAMGIGFGFCN[] array3 = new HAMGIGFGFCN[cNGMJOAOHPG.LDLNLDKLPCA.get_Item(num).GOIOPMDHAJD.Length];
			for (int num2 = 0; num2 < array3.Length; num2++)
			{
				array3[num2] = new HAMGIGFGFCN().FPKMHKKHJNA(cNGMJOAOHPG.LDLNLDKLPCA.get_Item(num).GOIOPMDHAJD[num2]);
			}
			AAAHAGPGAED[num] = new JBBPDFMNABI().PICAHDPAOGD(array3).MHPFMFKFPIC(cNGMJOAOHPG.LDLNLDKLPCA.get_Item(num).BOBMLGGPGJG.ToArray()).IDKJKCOJCHG(KIGFKKONIBP);
		}
	}
}

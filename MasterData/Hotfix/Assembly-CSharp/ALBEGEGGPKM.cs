using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using UnityEngine;

public class ALBEGEGGPKM : ELBEKOLBICK
{
	public enum DHPEPKFGOFI
	{
		Grid,
		Actor,
		ActorGroups,
		Pos,
		None,
		Role
	}

	[CompilerGenerated]
	private sealed class BFKBAEPLAHF
	{
		public int i;

		public ALBEGEGGPKM _003C_003E4__this;

		public BFKBAEPLAHF()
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

		internal Vector3 NMIIBAOCDGP()
		{
			return _003C_003E4__this.BINJGGDGFJJ.get_Item(i).position;
		}

		internal void IFFBJBMGKDO(Vector3 x)
		{
			_003C_003E4__this.BINJGGDGFJJ.get_Item(i).position = x;
		}
	}

	[CompilerGenerated]
	private sealed class CGGDEEJILMO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		public ALBEGEGGPKM _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/) > -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/) > -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CGGDEEJILMO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			ALBEGEGGPKM aLBEGEGGPKM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(time);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				aLBEGEGGPKM.GJMCIAKBNLO.m_XDamping = 0.5f;
				aLBEGEGGPKM.GJMCIAKBNLO.m_YDamping = 0.5f;
				aLBEGEGGPKM.GJMCIAKBNLO.m_ZDamping = 0.5f;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class IMAIJGBOGAN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int frameCount;

		public ALBEGEGGPKM _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ > -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ > -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public IMAIJGBOGAN(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			ALBEGEGGPKM aLBEGEGGPKM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < frameCount)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			aLBEGEGGPKM.GJMCIAKBNLO.m_XDamping = 0.5f;
			aLBEGEGGPKM.GJMCIAKBNLO.m_YDamping = 0.5f;
			aLBEGEGGPKM.GJMCIAKBNLO.m_ZDamping = 0.5f;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private CinemachineVirtualCamera NOBOLIFIBCB;

	private CinemachineFramingTransposer GJMCIAKBNLO;

	private CinemachineTargetGroup HOPAMMGAHGG;

	private List<Transform> BINJGGDGFJJ;

	private DHPEPKFGOFI JGGPJBJJHJP;

	private GameObject DCNJGJAHEJB;

	private bool CNCHJCGJPNG;

	private Dictionary<int, bool> CJDIJADGKDO = new Dictionary<int, bool>();

	private List<int> BGENCCHIOGM = new List<int>();

	[CompilerGenerated]
	private readonly int IMGDBPFDCLO__BackingField;

	private List<TweenerCore<Vector3, Vector3, VectorOptions>> IKENKMPFKID = new List<TweenerCore<Vector3, Vector3, VectorOptions>>();

	private TweenerCore<float, float, FloatOptions> JKLIHKAFPEK;

	private LIHKKCJNFNI IKLOMEAFGMP;

	private GEDOJPFMCMG LFDIHCMJFMF;

	private List<LIHKKCJNFNI> PEOCFEJBCGL;

	private EIHDBNODNHE AKAFIBALHIP;

	private EIHDBNODNHE EILEDOAPDAH;

	private EIHDBNODNHE LPLMOADDIGH;

	private EIHDBNODNHE MBKDHFNMOEG;

	private EIHDBNODNHE ABCNPCCOECP;

	public CinemachineVirtualCamera BDBNOABOLEK => NOBOLIFIBCB;

	public int GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
	}

	public void HJJIPPCMPDJ(float MKEMAJFGGCH, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD, bool PJJMKAKFGOJ = false)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		if (MKLGCENPBKL < 0.01f)
		{
			GJMCIAKBNLO.m_MinimumDistance = MKEMAJFGGCH;
			if (PJJMKAKFGOJ)
			{
				GJMCIAKBNLO.m_MaximumDistance = MKEMAJFGGCH;
				GJMCIAKBNLO.m_CameraDistance = MKEMAJFGGCH;
			}
		}
		else
		{
			FFGBLMBJBEL(MKEMAJFGGCH, KOIOGLNOFPH: true, MKLGCENPBKL, DLKCFCPAFPC.easeOutCubic, PJJMKAKFGOJ);
		}
	}

	public void HNIJIMDHBHI(float IMBDBDFDNLH)
	{
		GJMCIAKBNLO.m_XDamping = IMBDBDFDNLH;
	}

	private float JINBABFAHOK(float MANELGGPOFB, float IJJNBCPJIIM)
	{
		float result = MANELGGPOFB;
		if (MANELGGPOFB > 180f && IJJNBCPJIIM < 0f)
		{
			result = MANELGGPOFB - 360f;
		}
		return result;
	}

	public void EBAABKNHCCD(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (KOIOGLNOFPH || LPLMOADDIGH == null || !Mathf.Approximately(LPLMOADDIGH.BHPNAHLMIHE, IMBDBDFDNLH) || LPLMOADDIGH.MKLGCENPBKL - LPLMOADDIGH.GFALIFMFPKC > MKLGCENPBKL)
		{
			LPLMOADDIGH = new EIHDBNODNHE(JINBABFAHOK(NOBOLIFIBCB.transform.eulerAngles.z, IMBDBDFDNLH), IMBDBDFDNLH, MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	public void GPJIJEGLJML(float IMBDBDFDNLH)
	{
		GJMCIAKBNLO.m_ZDamping = IMBDBDFDNLH;
	}

	public void DDIDLNNLCHP()
	{
		NOBOLIFIBCB.Priority = 10;
	}

	public void BLBAAAGAFBD(float DHGMFPJDFNG, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		if (MKLGCENPBKL < 0.01f)
		{
			NOBOLIFIBCB.transform.eulerAngles = new Vector3(DHGMFPJDFNG, NOBOLIFIBCB.transform.eulerAngles.y, NOBOLIFIBCB.transform.eulerAngles.z);
		}
		else
		{
			JHCKBGJAEEB(DHGMFPJDFNG, KOIOGLNOFPH: true, MKLGCENPBKL, DLKCFCPAFPC.easeOutCubic);
		}
	}

	public ALBEGEGGPKM(GameObject JOKHGFMKLHL, int GFBDFBADECP, int OFEAMDIDEMG = -1)
	{
		IMGDBPFDCLO__BackingField = GFBDFBADECP;
		BINJGGDGFJJ = new List<Transform>();
		DCNJGJAHEJB = UnityEngine.Object.Instantiate(JOKHGFMKLHL, Singleton<KOLEMNJJNGK>.Instance.GLBFMEOGCKC, worldPositionStays: true);
		NOBOLIFIBCB = DCNJGJAHEJB.GetComponentInChildren<CinemachineVirtualCamera>();
		for (int i = 0; i < 10; i++)
		{
			GameObject gameObject = new GameObject("Cutscene_CameraTarget_" + GPNEDNDNELJ + "_" + i);
			gameObject.transform.SetParent(DCNJGJAHEJB.transform);
			BINJGGDGFJJ.Add(gameObject.transform);
		}
		HOPAMMGAHGG = DCNJGJAHEJB.GetComponentInChildren<CinemachineTargetGroup>();
		GJMCIAKBNLO = NOBOLIFIBCB.GetCinemachineComponent<CinemachineFramingTransposer>();
		GJMCIAKBNLO.m_XDamping = 0f;
		GJMCIAKBNLO.m_YDamping = 0f;
		GJMCIAKBNLO.m_ZDamping = 0f;
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(LIPGFDOBHFO(2));
		NOBOLIFIBCB.Follow = HOPAMMGAHGG.Transform;
		NOBOLIFIBCB.Priority = OFEAMDIDEMG;
	}

	[CompilerGenerated]
	private unsafe void MFLFDPANGNI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
		_ = null;
		/*Error near IL_0005: Invalid branch target*/;
	}

	[CompilerGenerated]
	private Vector3 FLEGGDMIDEJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void EBHHEMKIKNM(Vector3 MDLJCPCEJCM)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: stloc 49 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*/% /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xA6*/;
	}

	[CompilerGenerated]
	private void NJLACJAHFMN(Vector3 MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between VT and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (MDLJCPCEJCM != (Vector3)(object)8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xAB*/;
	}

	public unsafe void BNBCJCHHHJA(uint IANCNBIBDNB, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		LFDIHCMJFMF = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GLFBKBMLNJM(IANCNBIBDNB);
		if (LFDIHCMJFMF == null)
		{
			return;
		}
		JGGPJBJJHJP = DHPEPKFGOFI.Role;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[1];
		if (MKLGCENPBKL > 0.01f)
		{
			CNCHJCGJPNG = true;
			TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}, (Vector3 MDLJCPCEJCM) =>
			{
				//IL_0004: Invalid comparison between VT and I4
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (MDLJCPCEJCM != (Vector3)(object)8)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xAB*/;
			}, LFDIHCMJFMF.AMPNKEIAONA, MKLGCENPBKL).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
				_ = null;
				/*Error near IL_0005: Invalid branch target*/;
			}).SetEase(Ease.OutCubic);
			if (NDCFJNCLIOD)
			{
				IKENKMPFKID.Add(item);
			}
			if (BINJGGDGFJJ.Count > 0)
			{
				array[0] = new CinemachineTargetGroup.Target
				{
					target = BINJGGDGFJJ.get_Item(0),
					weight = 1f,
					radius = 1f
				};
			}
			HOPAMMGAHGG.m_Targets = array;
		}
		else
		{
			GJMCIAKBNLO.m_XDamping = 0f;
			GJMCIAKBNLO.m_YDamping = 0f;
			GJMCIAKBNLO.m_ZDamping = 0f;
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EOIALINABGA(0.1f));
			if (BINJGGDGFJJ.Count > 0)
			{
				BINJGGDGFJJ.get_Item(0).position = LFDIHCMJFMF.AMPNKEIAONA;
				array[0] = new CinemachineTargetGroup.Target
				{
					target = BINJGGDGFJJ.get_Item(0),
					weight = 1f,
					radius = 1f
				};
			}
			HOPAMMGAHGG.m_Targets = array;
		}
	}

	public Vector3 BJGMANCPMDE()
	{
		return DCNJGJAHEJB.transform.position;
	}

	public unsafe void HHNKDMJEBPO(Vector3 HIBJHKBGELE, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		JGGPJBJJHJP = DHPEPKFGOFI.Pos;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[1];
		if (MKLGCENPBKL > 0.01f)
		{
			CNCHJCGJPNG = true;
			TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}, (Vector3 MDLJCPCEJCM) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: stloc 49 (out-of-bounds)*/;
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0008: Stack underflow*/% /*Error near IL_0008: Stack underflow*/;
				/*Error near IL_0008: Unknown opcode: 0xA6*/;
			}, HIBJHKBGELE, MKLGCENPBKL).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
				_ = null;
				/*Error near IL_0005: Invalid branch target*/;
			}).SetEase(Ease.OutCubic);
			array[0] = new CinemachineTargetGroup.Target
			{
				target = BINJGGDGFJJ.get_Item(0),
				weight = 1f,
				radius = 1f
			};
			HOPAMMGAHGG.m_Targets = array;
			if (NDCFJNCLIOD)
			{
				IKENKMPFKID.Add(item);
			}
		}
		else
		{
			GJMCIAKBNLO.m_XDamping = 0f;
			GJMCIAKBNLO.m_YDamping = 0f;
			GJMCIAKBNLO.m_ZDamping = 0f;
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EOIALINABGA(0.1f));
			BINJGGDGFJJ.get_Item(0).position = HIBJHKBGELE;
			array[0] = new CinemachineTargetGroup.Target
			{
				target = BINJGGDGFJJ.get_Item(0),
				weight = 1f,
				radius = 1f
			};
			HOPAMMGAHGG.m_Targets = array;
			HOPAMMGAHGG.AGDMHCHGDGN();
		}
	}

	[CompilerGenerated]
	private void JNLADPKIMFI(Vector3 MDLJCPCEJCM)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: stloc 49 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*/% /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xA6*/;
	}

	public void ILIHDJBJCAD(float DHGMFPJDFNG, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		if (MKLGCENPBKL < 0.01f)
		{
			NOBOLIFIBCB.transform.eulerAngles = new Vector3(NOBOLIFIBCB.transform.eulerAngles.x, DHGMFPJDFNG, NOBOLIFIBCB.transform.eulerAngles.z);
		}
		else
		{
			LOHCNAOFPNG(DHGMFPJDFNG, KOIOGLNOFPH: true, MKLGCENPBKL, DLKCFCPAFPC.easeOutCubic);
		}
	}

	public void KFOMEHBBGKM(LIHKKCJNFNI HLENOEFFOKD, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		JGGPJBJJHJP = DHPEPKFGOFI.Actor;
		IKLOMEAFGMP = HLENOEFFOKD;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[1];
		if (MKLGCENPBKL > 0.01f)
		{
			CNCHJCGJPNG = true;
			PLLHDAOPCPI(0f, 0f, 0f);
			TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}, (Vector3 MDLJCPCEJCM) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: stloc 49 (out-of-bounds)*/;
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0008: Stack underflow*/% /*Error near IL_0008: Stack underflow*/;
				/*Error near IL_0008: Unknown opcode: 0xA6*/;
			}, HLENOEFFOKD.NKMOINJJAOP(), MKLGCENPBKL).OnComplete(() =>
			{
				CNCHJCGJPNG = false;
				PLLHDAOPCPI(0.5f, 0.5f, 0.5f);
			}).SetEase(Ease.OutCubic);
			if (NDCFJNCLIOD)
			{
				IKENKMPFKID.Add(item);
			}
			array[0] = new CinemachineTargetGroup.Target
			{
				target = BINJGGDGFJJ.get_Item(0),
				weight = 1f,
				radius = 1f
			};
			HOPAMMGAHGG.m_Targets = array;
		}
		else
		{
			GJMCIAKBNLO.m_XDamping = 0f;
			GJMCIAKBNLO.m_YDamping = 0f;
			GJMCIAKBNLO.m_ZDamping = 0f;
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EOIALINABGA(0.1f));
			array[0] = new CinemachineTargetGroup.Target
			{
				target = BINJGGDGFJJ.get_Item(0),
				weight = 1f,
				radius = 1f
			};
			HOPAMMGAHGG.m_Targets = array;
		}
	}

	public void AHDEMMGCNFF(int OFEAMDIDEMG)
	{
		NOBOLIFIBCB.Priority = OFEAMDIDEMG;
	}

	public void AJGNPGBMIND(float DHGMFPJDFNG, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		if (MKLGCENPBKL < 0.01f)
		{
			NOBOLIFIBCB.transform.eulerAngles = new Vector3(NOBOLIFIBCB.transform.eulerAngles.x, NOBOLIFIBCB.transform.eulerAngles.y, DHGMFPJDFNG);
		}
		else
		{
			EBAABKNHCCD(DHGMFPJDFNG, KOIOGLNOFPH: true, MKLGCENPBKL, DLKCFCPAFPC.easeOutCubic);
		}
	}

	public void FBNAIMJMFOE(bool IMBDBDFDNLH, double LMPKNNDBFFF)
	{
		int num = (int)(LMPKNNDBFFF * 1000.0);
		if (!CJDIJADGKDO.ContainsKey(num))
		{
			CJDIJADGKDO.set_Item(num, IMBDBDFDNLH);
			BGENCCHIOGM.Add(num);
		}
	}

	[CompilerGenerated]
	private unsafe void KLMBOLLDNKA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
		_ = null;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public void DOFJPMGEBAF()
	{
		if (GJMCIAKBNLO.FollowTarget != null)
		{
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221049u, GJMCIAKBNLO.FollowTarget.position, 0f);
			dNJBEJGCEKM.HPBNKJPDKIC("CameraZoomDistance", (object)GJMCIAKBNLO.m_MinimumDistance);
			dNJBEJGCEKM.HPBNKJPDKIC("CameraRotateAngleY", (object)NOBOLIFIBCB.transform.eulerAngles.y);
			Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		}
	}

	public unsafe void APCDAHFCCPG(uint FOOKPHHLEJB, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		JGGPJBJJHJP = DHPEPKFGOFI.Grid;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[1];
		if (MKLGCENPBKL > 0.01f)
		{
			CNCHJCGJPNG = true;
			TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}, (Vector3 MDLJCPCEJCM) =>
			{
				//IL_0004: Invalid comparison between VT and I4
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (MDLJCPCEJCM != (Vector3)(object)8)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xAB*/;
			}, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(FOOKPHHLEJB).DNDDFBCEICN, MKLGCENPBKL).OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
				_ = null;
				/*Error near IL_0005: Invalid branch target*/;
			}).SetEase(Ease.OutCubic);
			if (NDCFJNCLIOD)
			{
				IKENKMPFKID.Add(item);
			}
			if (BINJGGDGFJJ.Count > 0)
			{
				array[0] = new CinemachineTargetGroup.Target
				{
					target = BINJGGDGFJJ.get_Item(0),
					weight = 1f,
					radius = 1f
				};
			}
			HOPAMMGAHGG.m_Targets = array;
		}
		else
		{
			GJMCIAKBNLO.m_XDamping = 0f;
			GJMCIAKBNLO.m_YDamping = 0f;
			GJMCIAKBNLO.m_ZDamping = 0f;
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EOIALINABGA(0.1f));
			if (BINJGGDGFJJ.Count > 0)
			{
				BINJGGDGFJJ.get_Item(0).position = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(FOOKPHHLEJB).DNDDFBCEICN;
				array[0] = new CinemachineTargetGroup.Target
				{
					target = BINJGGDGFJJ.get_Item(0),
					weight = 1f,
					radius = 1f
				};
			}
			HOPAMMGAHGG.m_Targets = array;
		}
	}

	[CompilerGenerated]
	private void OHHCPKBJDOH(Vector3 MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between VT and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (MDLJCPCEJCM != (Vector3)(object)8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xAB*/;
	}

	public void DFOECBNDIEP(float IMBDBDFDNLH)
	{
		GJMCIAKBNLO.m_YDamping = IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private Vector3 BCPPLPCGHKE()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void NPCCODKHHIH(double LMPKNNDBFFF)
	{
		int key = (int)(LMPKNNDBFFF * 1000.0);
		if (CJDIJADGKDO.ContainsKey(key) || BGENCCHIOGM.Count <= 0)
		{
			return;
		}
		int key2 = BGENCCHIOGM.get_Item(BGENCCHIOGM.Count - 1);
		bool flag = false;
		if (CJDIJADGKDO.ContainsKey(key2))
		{
			flag = CJDIJADGKDO.get_Item(key2);
		}
		if (!flag)
		{
			return;
		}
		if (IKENKMPFKID != null)
		{
			foreach (TweenerCore<Vector3, Vector3, VectorOptions> item in IKENKMPFKID)
			{
				item.Kill();
			}
			IKENKMPFKID.Clear();
		}
		if (JKLIHKAFPEK != null)
		{
			JKLIHKAFPEK.Kill();
			JKLIHKAFPEK = null;
		}
		AKAFIBALHIP = null;
		EILEDOAPDAH = null;
		MBKDHFNMOEG = null;
		ABCNPCCOECP = null;
	}

	public void LOHCNAOFPNG(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (KOIOGLNOFPH || EILEDOAPDAH == null || !Mathf.Approximately(EILEDOAPDAH.BHPNAHLMIHE, IMBDBDFDNLH) || EILEDOAPDAH.MKLGCENPBKL - EILEDOAPDAH.GFALIFMFPKC > MKLGCENPBKL)
		{
			EILEDOAPDAH = new EIHDBNODNHE(JINBABFAHOK(NOBOLIFIBCB.transform.eulerAngles.y, IMBDBDFDNLH), IMBDBDFDNLH, MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	public void JHCKBGJAEEB(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (KOIOGLNOFPH || AKAFIBALHIP == null || !Mathf.Approximately(AKAFIBALHIP.BHPNAHLMIHE, IMBDBDFDNLH) || AKAFIBALHIP.MKLGCENPBKL - AKAFIBALHIP.GFALIFMFPKC > MKLGCENPBKL)
		{
			AKAFIBALHIP = new EIHDBNODNHE(JINBABFAHOK(NOBOLIFIBCB.transform.eulerAngles.x, IMBDBDFDNLH), IMBDBDFDNLH, MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	[IteratorStateMachine(typeof(CGGDEEJILMO))]
	private IEnumerator EOIALINABGA(float LMPKNNDBFFF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CGGDEEJILMO(0)
		{
			_003C_003E4__this = this,
			time = LMPKNNDBFFF
		};
	}

	[CompilerGenerated]
	private void KKGFEFMFLJB()
	{
		CNCHJCGJPNG = false;
		PLLHDAOPCPI(0.5f, 0.5f, 0.5f);
	}

	public void GCOIBHGFMOC()
	{
		foreach (TweenerCore<Vector3, Vector3, VectorOptions> item in IKENKMPFKID)
		{
			item?.Kill();
		}
		IKENKMPFKID.Clear();
		foreach (Transform item2 in BINJGGDGFJJ)
		{
			if (item2 != null)
			{
				UnityEngine.Object.Destroy(item2.gameObject);
			}
		}
		BINJGGDGFJJ.Clear();
		JGGPJBJJHJP = DHPEPKFGOFI.None;
		UnityEngine.Object.Destroy(DCNJGJAHEJB);
		if (JKLIHKAFPEK != null)
		{
			JKLIHKAFPEK.Kill();
		}
		CJDIJADGKDO.Clear();
		BGENCCHIOGM.Clear();
	}

	[CompilerGenerated]
	private Vector3 GBKABHKFDJH()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void FFGBLMBJBEL(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear, bool PJJMKAKFGOJ = false)
	{
		if (KOIOGLNOFPH || MBKDHFNMOEG == null || !Mathf.Approximately(MBKDHFNMOEG.BHPNAHLMIHE, IMBDBDFDNLH) || MBKDHFNMOEG.MKLGCENPBKL - MBKDHFNMOEG.GFALIFMFPKC > MKLGCENPBKL)
		{
			MBKDHFNMOEG = new EIHDBNODNHE(GJMCIAKBNLO.m_MinimumDistance, IMBDBDFDNLH, MKLGCENPBKL, PAPJDGEPNMB);
		}
		if (PJJMKAKFGOJ && (KOIOGLNOFPH || ABCNPCCOECP == null || !Mathf.Approximately(ABCNPCCOECP.BHPNAHLMIHE, IMBDBDFDNLH) || ABCNPCCOECP.MKLGCENPBKL - ABCNPCCOECP.GFALIFMFPKC > MKLGCENPBKL))
		{
			ABCNPCCOECP = new EIHDBNODNHE(GJMCIAKBNLO.m_MaximumDistance, IMBDBDFDNLH, MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	public void PLLHDAOPCPI(float MDLJCPCEJCM, float JNMGEKPDOCF, float DMDHHKAKIGL)
	{
		HNIJIMDHBHI(MDLJCPCEJCM);
		DFOECBNDIEP(JNMGEKPDOCF);
		GPJIJEGLJML(DMDHHKAKIGL);
	}

	[CompilerGenerated]
	private unsafe void JKCCCGNOOGB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
		_ = null;
		/*Error near IL_0005: Invalid branch target*/;
	}

	[CompilerGenerated]
	private unsafe void GAKKGDADNKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
		_ = null;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public void Update()
	{
		Vector3 zero = Vector3.zero;
		if (AKAFIBALHIP != null)
		{
			zero = NOBOLIFIBCB.transform.eulerAngles;
			AKAFIBALHIP.Update(Time.deltaTime);
			zero.x = AKAFIBALHIP.IMBDBDFDNLH;
			NOBOLIFIBCB.transform.eulerAngles = zero;
			if (AKAFIBALHIP.OGLKPEKPCIA)
			{
				AKAFIBALHIP = null;
			}
		}
		if (EILEDOAPDAH != null)
		{
			zero = NOBOLIFIBCB.transform.eulerAngles;
			EILEDOAPDAH.Update(Time.deltaTime);
			zero.y = EILEDOAPDAH.IMBDBDFDNLH;
			NOBOLIFIBCB.transform.eulerAngles = zero;
			if (EILEDOAPDAH.OGLKPEKPCIA)
			{
				EILEDOAPDAH = null;
			}
		}
		if (LPLMOADDIGH != null)
		{
			zero = NOBOLIFIBCB.transform.eulerAngles;
			LPLMOADDIGH.Update(Time.deltaTime);
			zero.z = LPLMOADDIGH.IMBDBDFDNLH;
			NOBOLIFIBCB.transform.eulerAngles = zero;
			if (LPLMOADDIGH.OGLKPEKPCIA)
			{
				LPLMOADDIGH = null;
			}
		}
		float num = 0f;
		if (MBKDHFNMOEG != null)
		{
			MBKDHFNMOEG.Update(Time.deltaTime);
			num = MBKDHFNMOEG.IMBDBDFDNLH;
			GJMCIAKBNLO.m_MinimumDistance = num;
			if (MBKDHFNMOEG.OGLKPEKPCIA)
			{
				MBKDHFNMOEG = null;
			}
		}
		if (ABCNPCCOECP != null)
		{
			ABCNPCCOECP.Update(Time.deltaTime);
			num = ABCNPCCOECP.IMBDBDFDNLH;
			GJMCIAKBNLO.m_MaximumDistance = num;
			if (ABCNPCCOECP.OGLKPEKPCIA)
			{
				ABCNPCCOECP = null;
			}
		}
		if (CNCHJCGJPNG)
		{
			return;
		}
		switch (JGGPJBJJHJP)
		{
		case DHPEPKFGOFI.Role:
			if (LFDIHCMJFMF != null)
			{
				BINJGGDGFJJ.get_Item(0).position = LFDIHCMJFMF.AMPNKEIAONA;
			}
			break;
		case DHPEPKFGOFI.Actor:
			BINJGGDGFJJ.get_Item(0).position = IKLOMEAFGMP.NKMOINJJAOP();
			break;
		case DHPEPKFGOFI.ActorGroups:
		{
			for (int i = 0; i < PEOCFEJBCGL.Count; i++)
			{
				BINJGGDGFJJ.get_Item(i).position = PEOCFEJBCGL.get_Item(i).NKMOINJJAOP();
			}
			break;
		}
		case DHPEPKFGOFI.Grid:
		case DHPEPKFGOFI.Pos:
		case DHPEPKFGOFI.None:
			break;
		}
	}

	public void HNPHKAPEDGL(KJGEHHLCMEP GDOKHMHOCKH)
	{
		if (GJMCIAKBNLO == null)
		{
			GJMCIAKBNLO = NOBOLIFIBCB.GetCinemachineComponent<CinemachineFramingTransposer>();
		}
		if (GJMCIAKBNLO == null)
		{
			GJMCIAKBNLO = NOBOLIFIBCB.AddCinemachineComponent<CinemachineFramingTransposer>();
		}
		switch (GDOKHMHOCKH)
		{
		case KJGEHHLCMEP.FollowTarget:
			GJMCIAKBNLO.enabled = true;
			break;
		case KJGEHHLCMEP.Free:
			GJMCIAKBNLO.enabled = false;
			break;
		}
	}

	[CompilerGenerated]
	private Vector3 FIKGFDEEPNG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != -1)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ <= 940943195)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	[IteratorStateMachine(typeof(IMAIJGBOGAN))]
	private IEnumerator LIPGFDOBHFO(int EKBHLHACOJD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IMAIJGBOGAN(0)
		{
			_003C_003E4__this = this,
			frameCount = EKBHLHACOJD
		};
	}

	public unsafe void OGGGJBAANPD(List<LIHKKCJNFNI> AACBPBBMNOJ, float MKLGCENPBKL, double LMPKNNDBFFF, bool NDCFJNCLIOD)
	{
		NPCCODKHHIH(LMPKNNDBFFF);
		JGGPJBJJHJP = DHPEPKFGOFI.ActorGroups;
		PEOCFEJBCGL = AACBPBBMNOJ;
		CinemachineTargetGroup.Target[] array = new CinemachineTargetGroup.Target[AACBPBBMNOJ.Count];
		if (Math.Abs(MKLGCENPBKL - 0.5f) > 0.01f)
		{
			CNCHJCGJPNG = true;
			BFKBAEPLAHF CS_0024_003C_003E8__locals9 = new BFKBAEPLAHF();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			CS_0024_003C_003E8__locals9.i = 0;
			while (CS_0024_003C_003E8__locals9.i < AACBPBBMNOJ.Count)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> item = DOTween.To(() => CS_0024_003C_003E8__locals9._003C_003E4__this.BINJGGDGFJJ.get_Item(CS_0024_003C_003E8__locals9.i).position, (Vector3 x) =>
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.BINJGGDGFJJ.get_Item(CS_0024_003C_003E8__locals9.i).position = x;
				}, AACBPBBMNOJ.get_Item(CS_0024_003C_003E8__locals9.i).NKMOINJJAOP(), MKLGCENPBKL).OnComplete(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: stloc 2 (out-of-bounds)*/;
					_ = null;
					/*Error near IL_0005: Invalid branch target*/;
				}).SetEase(Ease.OutCubic);
				if (NDCFJNCLIOD)
				{
					IKENKMPFKID.Add(item);
				}
				CS_0024_003C_003E8__locals9.i++;
			}
			HOPAMMGAHGG.m_Targets = array;
		}
		else
		{
			GJMCIAKBNLO.m_XDamping = 0f;
			GJMCIAKBNLO.m_YDamping = 0f;
			GJMCIAKBNLO.m_ZDamping = 0f;
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EOIALINABGA(0.1f));
			for (int num = 0; num < AACBPBBMNOJ.Count; num++)
			{
				array[num] = new CinemachineTargetGroup.Target
				{
					target = BINJGGDGFJJ.get_Item(num),
					weight = 1f,
					radius = 1f
				};
			}
			HOPAMMGAHGG.m_Targets = array;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class GBJHEPKPMEP
{
	public class DPFMLNNIOBG
	{
		public int FKGCAHLAGBP;

		public int MPNDBHLEIEH;

		public DPFMLNNIOBG()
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

	[CompilerGenerated]
	private sealed class ELJGNOGKJCL
	{
		public int index;

		public int[] newVisibleWindow;

		public Func<DPFMLNNIOBG, bool> _003C_003E9__0;

		public Func<DPFMLNNIOBG, bool> _003C_003E9__1;

		internal bool ICBIFECJOPA(DPFMLNNIOBG v)
		{
			return v.MPNDBHLEIEH == index;
		}

		public ELJGNOGKJCL()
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

		internal bool LNJBLEEHFJC(DPFMLNNIOBG v)
		{
			return v.MPNDBHLEIEH == newVisibleWindow[1] - newVisibleWindow[0] - index;
		}
	}

	[CompilerGenerated]
	private sealed class IFIFPFGLOLP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GBJHEPKPMEP _003C_003E4__this;

		private int _003CrequireItemCount_003E5__2;

		private bool _003CneedNotifyLayoutDone_003E5__3;

		private int _003Ci_003E5__4;

		private bool _003CisNew_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 103 (out-of-bounds)*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 103 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public IFIFPFGLOLP(int _003C_003E1__state)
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
			GBJHEPKPMEP gBJHEPKPMEP = _003C_003E4__this;
			OONLPLPJHMF oONLPLPJHMF;
			Vector2 vector;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CrequireItemCount_003E5__2 = gBJHEPKPMEP.DINKGKGJAPL * gBJHEPKPMEP.MLBDPKMNIJE;
				if (gBJHEPKPMEP.OGIACBIKDNO < gBJHEPKPMEP.DINKGKGJAPL * gBJHEPKPMEP.MLBDPKMNIJE)
				{
					_003CrequireItemCount_003E5__2 = gBJHEPKPMEP.OGIACBIKDNO;
				}
				gBJHEPKPMEP.LOMHIJOPGLB.Clear();
				for (int i = 0; i < gBJHEPKPMEP.FJCKKPPFOEF.Count; i++)
				{
					gBJHEPKPMEP.FJCKKPPFOEF.get_Item(i).DOBGCNIGHBB.alpha = 0f;
					gBJHEPKPMEP.FJCKKPPFOEF.get_Item(i).DOBGCNIGHBB.blocksRaycasts = false;
					gBJHEPKPMEP.FJCKKPPFOEF.get_Item(i).DNGMPHCIJAM.name = "item_";
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				oONLPLPJHMF = null;
				_003CneedNotifyLayoutDone_003E5__3 = gBJHEPKPMEP.BENNMEADIHC.EAKLJEEKHFE();
				if (gBJHEPKPMEP.IJFGAOLEKEH == null)
				{
					gBJHEPKPMEP.IJFGAOLEKEH = new List<GameObject>();
				}
				else
				{
					gBJHEPKPMEP.IJFGAOLEKEH.Clear();
				}
				_003Ci_003E5__4 = 0;
				goto IL_0338;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01c4;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0326;
				}
				IL_0326:
				_003Ci_003E5__4++;
				goto IL_0338;
				IL_0338:
				if (_003Ci_003E5__4 < _003CrequireItemCount_003E5__2)
				{
					_003CisNew_003E5__5 = false;
					if (gBJHEPKPMEP.FJCKKPPFOEF.Count <= _003Ci_003E5__4)
					{
						oONLPLPJHMF = gBJHEPKPMEP.LFHCMNLHEPO(_003Ci_003E5__4);
						RectTransform rectTransform = oONLPLPJHMF.AJCPPGBMDJO;
						rectTransform.anchorMin = Vector2.up;
						rectTransform.anchorMax = Vector2.up;
						rectTransform.sizeDelta = gBJHEPKPMEP.BENNMEADIHC.GNPBLFGJKDM;
						gBJHEPKPMEP.FJCKKPPFOEF.Add(oONLPLPJHMF);
						_003CisNew_003E5__5 = true;
						if (_003Ci_003E5__4 % gBJHEPKPMEP.PINKCEPEMJI == 0)
						{
							oONLPLPJHMF.DOBGCNIGHBB.alpha = 0f;
							_003C_003E2__current = null;
							_003C_003E1__state = 2;
							return true;
						}
					}
					goto IL_01c4;
				}
				if (_003CneedNotifyLayoutDone_003E5__3)
				{
					gBJHEPKPMEP.BENNMEADIHC.NMAMFNCMCIL(gBJHEPKPMEP.IJFGAOLEKEH.ToArray());
					gBJHEPKPMEP.IJFGAOLEKEH.Clear();
				}
				gBJHEPKPMEP.CDJGDCPKBKN = null;
				if (gBJHEPKPMEP.ACPBCBKPPNM)
				{
					gBJHEPKPMEP.HHOIKPGOIGF(ABGIDPCIHHI: true);
					gBJHEPKPMEP.ACPBCBKPPNM = false;
				}
				return false;
				IL_01c4:
				oONLPLPJHMF = gBJHEPKPMEP.FJCKKPPFOEF.get_Item(_003Ci_003E5__4);
				oONLPLPJHMF.DOBGCNIGHBB.alpha = 1f;
				oONLPLPJHMF.DOBGCNIGHBB.blocksRaycasts = true;
				gBJHEPKPMEP.LOMHIJOPGLB.AddLast(new DPFMLNNIOBG
				{
					FKGCAHLAGBP = _003Ci_003E5__4,
					MPNDBHLEIEH = _003Ci_003E5__4
				});
				if (!gBJHEPKPMEP.BENNMEADIHC.FGFMFMBIPKO)
				{
					oONLPLPJHMF.DNGMPHCIJAM.name = $"item_{_003Ci_003E5__4}";
				}
				if (_003CneedNotifyLayoutDone_003E5__3)
				{
					gBJHEPKPMEP.IJFGAOLEKEH.Add(oONLPLPJHMF.DNGMPHCIJAM);
				}
				if (gBJHEPKPMEP.BENNMEADIHC.PLPAJEHLGFB == null)
				{
					UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
				}
				else
				{
					gBJHEPKPMEP.BENNMEADIHC.PLPAJEHLGFB(_003Ci_003E5__4, oONLPLPJHMF);
				}
				vector = gBJHEPKPMEP.IEMFEINKEMA(gBJHEPKPMEP.PINKCEPEMJI, gBJHEPKPMEP.JDHLHIKLIPN, _003Ci_003E5__4);
				oONLPLPJHMF.AJCPPGBMDJO.localPosition = vector;
				if (!_003CisNew_003E5__5 | _003CneedNotifyLayoutDone_003E5__3)
				{
					gBJHEPKPMEP.BENNMEADIHC.OBMNFHECBON(oONLPLPJHMF.DNGMPHCIJAM, _003Ci_003E5__4);
				}
				gBJHEPKPMEP.GALJGCEAGHK(oONLPLPJHMF.AJCPPGBMDJO, vector, gBJHEPKPMEP.BENNMEADIHC.GNPBLFGJKDM);
				if (_003Ci_003E5__4 % gBJHEPKPMEP.PINKCEPEMJI == 1)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_0326;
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
	private sealed class ILCCKDJDBKN
	{
		public int index;

		public Func<DPFMLNNIOBG, bool> _003C_003E9__0;

		internal bool DLOLNMHNOLD(DPFMLNNIOBG virtualListItemExNew)
		{
			return virtualListItemExNew.FKGCAHLAGBP == index;
		}

		public ILCCKDJDBKN()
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

	[CompilerGenerated]
	private sealed class LFEFDKKJLMD
	{
		public int index;

		public Func<DPFMLNNIOBG, bool> _003C_003E9__0;

		public LFEFDKKJLMD()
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

		internal bool HNIGPFECBGI(DPFMLNNIOBG virtualListItemExNew)
		{
			return virtualListItemExNew.FKGCAHLAGBP == index;
		}
	}

	public const int CEFONENAMCI = 64;

	public GPMMKEIEHNJ BENNMEADIHC;

	public int DINKGKGJAPL = 1;

	public int MLBDPKMNIJE = 1;

	private int PINKCEPEMJI = 1;

	private int JDHLHIKLIPN = 1;

	protected List<OONLPLPJHMF> FJCKKPPFOEF = new List<OONLPLPJHMF>(64);

	private LinkedList<DPFMLNNIOBG> LOMHIJOPGLB = new LinkedList<DPFMLNNIOBG>();

	private float BKAHDCCPEHL;

	private List<GameObject> IJFGAOLEKEH;

	private bool KHDACMIJBPB;

	private bool ACPBCBKPPNM;

	private Coroutine CDJGDCPKBKN;

	protected int OGIACBIKDNO;

	private Vector2 PLNODMDBAGF;

	private Vector2 LMCILLIGLDM;

	private static Vector3[] OAFJKNEONNM = new Vector3[4];

	public List<OONLPLPJHMF> OLDCFFCHHMK => FJCKKPPFOEF;

	public int NDHGHLJMJKB
	{
		get
		{
			return OGIACBIKDNO;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value != OGIACBIKDNO)
			{
				OGIACBIKDNO = value;
				NIOGHGCMGNP();
				Vector2 vector = CADAPIANACE();
				DINKGKGJAPL = (int)vector.x;
				MLBDPKMNIJE = (int)vector.y;
				if (BENNMEADIHC.EBIJOMFBNKF)
				{
					DINKGKGJAPL++;
				}
				else
				{
					MLBDPKMNIJE++;
				}
				NIOGHGCMGNP();
				EOGOLICEBPL();
			}
			if (CDJGDCPKBKN != null)
			{
				GameRoot.Instance.StopCoroutine(CDJGDCPKBKN);
				CDJGDCPKBKN = null;
			}
		}
	}

	public void KBIEPEIGKDF()
	{
		if (KHDACMIJBPB)
		{
			if (CDJGDCPKBKN != null)
			{
				GameRoot.Instance.StopCoroutine(CDJGDCPKBKN);
			}
			if (BENNMEADIHC.EAKLJEEKHFE())
			{
				BENNMEADIHC.FAIHKKEGFJB(IGPEHFOJPBB: false);
			}
			for (int i = 0; i < FJCKKPPFOEF.Count; i++)
			{
				FJCKKPPFOEF.get_Item(i).DOBGCNIGHBB.alpha = 0f;
			}
			CDJGDCPKBKN = GameRoot.Instance.StartCoroutine(IBEKIMBBLHJ());
			KHDACMIJBPB = false;
		}
	}

	protected OONLPLPJHMF LFHCMNLHEPO(int JFDBEBMJNEE)
	{
		if (BENNMEADIHC.ABEOKLHACPO == null)
		{
			UnityEngine.Debug.LogError("You should assign itemProvider first!!!");
			return new OONLPLPJHMF();
		}
		OONLPLPJHMF oONLPLPJHMF = BENNMEADIHC.ABEOKLHACPO();
		if (oONLPLPJHMF == null)
		{
			UnityEngine.Debug.LogError("You should make sure itemProvider return GameObject !!!");
			return new OONLPLPJHMF();
		}
		LayoutElement layoutElement = oONLPLPJHMF.DNGMPHCIJAM.GetComponent<LayoutElement>();
		if (layoutElement == null)
		{
			layoutElement = oONLPLPJHMF.DNGMPHCIJAM.AddComponent<LayoutElement>();
		}
		layoutElement.ignoreLayout = true;
		if (oONLPLPJHMF.DNGMPHCIJAM.GetComponent<CanvasGroup>() == null)
		{
			oONLPLPJHMF.DNGMPHCIJAM.AddComponent<CanvasGroup>();
		}
		return oONLPLPJHMF;
	}

	public GBJHEPKPMEP(GPMMKEIEHNJ PFCFBMGOGMH)
	{
		BENNMEADIHC = PFCFBMGOGMH;
	}

	private void NIOGHGCMGNP()
	{
		Vector2 vector = MHPPCIHFNBN(OGIACBIKDNO);
		if (BENNMEADIHC.LOAIICGOGCJ && BENNMEADIHC.FCMKJABEDAA.anchorMin == Vector2.zero && BENNMEADIHC.FCMKJABEDAA.anchorMax == Vector2.one)
		{
			BENNMEADIHC.FCMKJABEDAA.anchoredPosition = Vector2.zero;
			BENNMEADIHC.FCMKJABEDAA.sizeDelta = new Vector2(0f, vector.y - BENNMEADIHC.KFDHPCJLIPL.rect.height);
		}
		else if (BENNMEADIHC.EBIJOMFBNKF && BENNMEADIHC.FCMKJABEDAA.anchorMin == Vector2.zero && BENNMEADIHC.FCMKJABEDAA.anchorMax == Vector2.one)
		{
			BENNMEADIHC.FCMKJABEDAA.anchoredPosition = Vector2.zero;
			BENNMEADIHC.FCMKJABEDAA.sizeDelta = new Vector2(vector.x - BENNMEADIHC.KFDHPCJLIPL.rect.width, 0f);
		}
		else
		{
			BENNMEADIHC.FCMKJABEDAA.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0f, vector.x);
			BENNMEADIHC.FCMKJABEDAA.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0f, vector.y);
		}
	}

	private static Rect OGOAIPLCFON(RectTransform ODKMBEEDKME, float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		ODKMBEEDKME.GetWorldCorners(OAFJKNEONNM);
		float num = Mathf.Abs(OAFJKNEONNM[2].x - OAFJKNEONNM[0].x);
		float num2 = Mathf.Abs(OAFJKNEONNM[2].y - OAFJKNEONNM[0].y);
		FGCMPAFPBJP = FGCMPAFPBJP * num / ODKMBEEDKME.rect.width;
		KLCPEBDGJAM = KLCPEBDGJAM * num2 / ODKMBEEDKME.rect.height;
		return new Rect(OAFJKNEONNM[0].x - FGCMPAFPBJP, OAFJKNEONNM[0].y - KLCPEBDGJAM, num + FGCMPAFPBJP * 2f, num2 + KLCPEBDGJAM * 2f);
	}

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		ILCCKDJDBKN CS_0024_003C_003E8__locals7 = new ILCCKDJDBKN();
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		using (IEnumerator<DPFMLNNIOBG> enumerator = LOMHIJOPGLB.Where((DPFMLNNIOBG virtualListItemExNew) => virtualListItemExNew.FKGCAHLAGBP == CS_0024_003C_003E8__locals7.index).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				DPFMLNNIOBG current = enumerator.Current;
				CS_0024_003C_003E8__locals7.index = current.MPNDBHLEIEH;
			}
		}
		if (CS_0024_003C_003E8__locals7.index < 0 || CS_0024_003C_003E8__locals7.index >= OGIACBIKDNO)
		{
			return;
		}
		OONLPLPJHMF oONLPLPJHMF = FJCKKPPFOEF.get_Item(CS_0024_003C_003E8__locals7.index);
		if (oONLPLPJHMF != null)
		{
			if (BENNMEADIHC.PLPAJEHLGFB == null)
			{
				UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
			}
			else
			{
				BENNMEADIHC.PLPAJEHLGFB(CS_0024_003C_003E8__locals7.index, oONLPLPJHMF);
			}
		}
	}

	private Vector2 CADAPIANACE()
	{
		Vector2 size = BENNMEADIHC.KFDHPCJLIPL.rect.size;
		int num;
		int num2;
		if (BENNMEADIHC.EBIJOMFBNKF)
		{
			num = Mathf.CeilToInt((size.x - (float)BENNMEADIHC.LIAJHOKAFPH.left) / (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x));
			num2 = Mathf.FloorToInt((size.y - (float)BENNMEADIHC.LIAJHOKAFPH.top - (float)BENNMEADIHC.LIAJHOKAFPH.bottom + BENNMEADIHC.BIOCKGJNEOP.y) / (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y));
		}
		else
		{
			num = Mathf.FloorToInt((size.x - (float)BENNMEADIHC.LIAJHOKAFPH.left - (float)BENNMEADIHC.LIAJHOKAFPH.right + BENNMEADIHC.BIOCKGJNEOP.x) / (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x));
			num2 = Mathf.CeilToInt((size.y - (float)BENNMEADIHC.LIAJHOKAFPH.top) / (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y));
		}
		return new Vector2(num, num2);
	}

	private Vector2 IEMFEINKEMA(int BIAKCBCOBFL, int ANIPGKFACOL, int JFDBEBMJNEE)
	{
		int num = ((!BENNMEADIHC.LOAIICGOGCJ) ? ANIPGKFACOL : BIAKCBCOBFL);
		int num2;
		int num3;
		float num4;
		float num5;
		if (BENNMEADIHC.LOAIICGOGCJ)
		{
			num2 = JFDBEBMJNEE % num;
			num3 = JFDBEBMJNEE / num;
			num4 = (BENNMEADIHC.KFDHPCJLIPL.rect.width - (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x) * (float)PINKCEPEMJI + BENNMEADIHC.BIOCKGJNEOP.x) / 2f - (BENNMEADIHC.KFDHPCJLIPL.rect.width - BENNMEADIHC.FCMKJABEDAA.rect.width) / 2f;
			num5 = BENNMEADIHC.LIAJHOKAFPH.top;
		}
		else
		{
			num2 = JFDBEBMJNEE / num;
			num3 = JFDBEBMJNEE % num;
			num4 = BENNMEADIHC.LIAJHOKAFPH.left;
			num5 = (BENNMEADIHC.KFDHPCJLIPL.rect.height - (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y) * (float)JDHLHIKLIPN + BENNMEADIHC.BIOCKGJNEOP.y) / 2f - (BENNMEADIHC.KFDHPCJLIPL.rect.height - BENNMEADIHC.FCMKJABEDAA.rect.height) / 2f;
		}
		float x = (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x) * (float)num2 + num4;
		float y = (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y) * (float)num3 + num5;
		return new Vector2(x, y);
	}

	public void EOGOLICEBPL()
	{
		KHDACMIJBPB = true;
	}

	public void HHOIKPGOIGF(bool ABGIDPCIHHI = false)
	{
		ELJGNOGKJCL CS_0024_003C_003E8__locals18 = new ELJGNOGKJCL();
		if (!Application.isPlaying || NDHGHLJMJKB == 0)
		{
			return;
		}
		if (CDJGDCPKBKN != null || KHDACMIJBPB)
		{
			ACPBCBKPPNM = true;
			return;
		}
		Vector2 vector = BENNMEADIHC.FCMKJABEDAA.anchoredPosition - PLNODMDBAGF;
		if (!ABGIDPCIHHI && (BENNMEADIHC.FCMKJABEDAA.anchoredPosition - LMCILLIGLDM).sqrMagnitude < 1f)
		{
			return;
		}
		LMCILLIGLDM = BENNMEADIHC.FCMKJABEDAA.anchoredPosition;
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		if (BENNMEADIHC.EBIJOMFBNKF)
		{
			float num4 = 0f - vector.x;
			num = BENNMEADIHC.LIAJHOKAFPH.left;
			num2 = BENNMEADIHC.BIOCKGJNEOP.x;
			num3 = Mathf.Clamp(Mathf.FloorToInt((num4 - num) / (BENNMEADIHC.GNPBLFGJKDM.x + num2)), 0, PINKCEPEMJI) * JDHLHIKLIPN;
		}
		else
		{
			float y = vector.y;
			num = BENNMEADIHC.LIAJHOKAFPH.top;
			num2 = BENNMEADIHC.BIOCKGJNEOP.y;
			num3 = Mathf.Clamp(Mathf.FloorToInt((y - num) / (BENNMEADIHC.GNPBLFGJKDM.y + num2)), 0, JDHLHIKLIPN) * PINKCEPEMJI;
		}
		int num5 = Mathf.Min(num3 + MLBDPKMNIJE * DINKGKGJAPL, OGIACBIKDNO) - 1;
		num3 = Mathf.Min(num3, OGIACBIKDNO);
		if (LOMHIJOPGLB.Count <= 0)
		{
			return;
		}
		int[] array = new int[2]
		{
			LOMHIJOPGLB.First.Value.FKGCAHLAGBP,
			LOMHIJOPGLB.Last.Value.FKGCAHLAGBP
		};
		int num6 = array[1] - array[0];
		int num7 = num5 - num3;
		if (num6 > num7)
		{
			if (num3 == 0)
			{
				num5 = Mathf.Min(num3 + num6, OGIACBIKDNO - 1);
			}
			else
			{
				num3 = Mathf.Max(num5 - num6, 0);
			}
		}
		CS_0024_003C_003E8__locals18.newVisibleWindow = new int[2] { num3, num5 };
		CS_0024_003C_003E8__locals18.index = 0;
		DPFMLNNIOBG dPFMLNNIOBG = null;
		int num8 = 0;
		if (CS_0024_003C_003E8__locals18.newVisibleWindow[0] > array[0])
		{
			while (LOMHIJOPGLB.First.Value.FKGCAHLAGBP < CS_0024_003C_003E8__locals18.newVisibleWindow[0] && LOMHIJOPGLB.Last.Value.FKGCAHLAGBP < CS_0024_003C_003E8__locals18.newVisibleWindow[1])
			{
				bool flag = LOMHIJOPGLB.Last.Value.FKGCAHLAGBP < CS_0024_003C_003E8__locals18.newVisibleWindow[0];
				if (flag)
				{
					dPFMLNNIOBG = Enumerable.First(LOMHIJOPGLB, (DPFMLNNIOBG v) => v.MPNDBHLEIEH == CS_0024_003C_003E8__locals18.index);
					LOMHIJOPGLB.Remove(dPFMLNNIOBG);
					num8 = CS_0024_003C_003E8__locals18.newVisibleWindow[0] + dPFMLNNIOBG.MPNDBHLEIEH;
				}
				else
				{
					num8 = LOMHIJOPGLB.Last.Value.FKGCAHLAGBP + 1;
					dPFMLNNIOBG = LOMHIJOPGLB.First.Value;
				}
				dPFMLNNIOBG.FKGCAHLAGBP = num8;
				if (!BENNMEADIHC.FGFMFMBIPKO)
				{
					FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH).DNGMPHCIJAM.name = $"item_{num8}_{dPFMLNNIOBG.MPNDBHLEIEH}";
				}
				if (BENNMEADIHC.PLPAJEHLGFB == null)
				{
					UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
				}
				else
				{
					BENNMEADIHC.PLPAJEHLGFB(num8, FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH));
				}
				if (!flag)
				{
					LOMHIJOPGLB.RemoveFirst();
				}
				LOMHIJOPGLB.AddLast(dPFMLNNIOBG);
				Vector2 hIBJHKBGELE = IEMFEINKEMA(PINKCEPEMJI, JDHLHIKLIPN, dPFMLNNIOBG.FKGCAHLAGBP);
				GALJGCEAGHK(FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH).AJCPPGBMDJO, hIBJHKBGELE, BENNMEADIHC.GNPBLFGJKDM);
				CS_0024_003C_003E8__locals18.index++;
			}
		}
		else
		{
			if (CS_0024_003C_003E8__locals18.newVisibleWindow[0] >= array[0])
			{
				return;
			}
			while (LOMHIJOPGLB.Last.Value.FKGCAHLAGBP > CS_0024_003C_003E8__locals18.newVisibleWindow[1] && LOMHIJOPGLB.First.Value.FKGCAHLAGBP > CS_0024_003C_003E8__locals18.newVisibleWindow[0])
			{
				bool flag2 = LOMHIJOPGLB.First.Value.FKGCAHLAGBP > CS_0024_003C_003E8__locals18.newVisibleWindow[1];
				if (flag2)
				{
					dPFMLNNIOBG = Enumerable.Last(LOMHIJOPGLB, (DPFMLNNIOBG v) => v.MPNDBHLEIEH == CS_0024_003C_003E8__locals18.newVisibleWindow[1] - CS_0024_003C_003E8__locals18.newVisibleWindow[0] - CS_0024_003C_003E8__locals18.index);
					LOMHIJOPGLB.Remove(dPFMLNNIOBG);
					num8 = CS_0024_003C_003E8__locals18.newVisibleWindow[0] + dPFMLNNIOBG.MPNDBHLEIEH;
				}
				else
				{
					num8 = LOMHIJOPGLB.First.Value.FKGCAHLAGBP - 1;
					dPFMLNNIOBG = LOMHIJOPGLB.Last.Value;
				}
				dPFMLNNIOBG.FKGCAHLAGBP = num8;
				if (!BENNMEADIHC.FGFMFMBIPKO)
				{
					FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH).DNGMPHCIJAM.name = $"item_{num8}_{dPFMLNNIOBG.MPNDBHLEIEH}";
				}
				if (BENNMEADIHC.PLPAJEHLGFB == null)
				{
					UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
				}
				else
				{
					BENNMEADIHC.PLPAJEHLGFB(num8, FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH));
				}
				if (!flag2)
				{
					LOMHIJOPGLB.RemoveLast();
				}
				LOMHIJOPGLB.AddFirst(dPFMLNNIOBG);
				Vector2 hIBJHKBGELE2 = IEMFEINKEMA(PINKCEPEMJI, JDHLHIKLIPN, dPFMLNNIOBG.FKGCAHLAGBP);
				GALJGCEAGHK(FJCKKPPFOEF.get_Item(dPFMLNNIOBG.MPNDBHLEIEH).AJCPPGBMDJO, hIBJHKBGELE2, BENNMEADIHC.GNPBLFGJKDM);
				CS_0024_003C_003E8__locals18.index++;
			}
		}
	}

	private Vector2 JGGPIHGDODB(int ODCLEJNOGJF)
	{
		int num = 1;
		int num2 = 1;
		float height = BENNMEADIHC.KFDHPCJLIPL.rect.height;
		int num3 = Mathf.Max(1, Mathf.FloorToInt((height - (float)BENNMEADIHC.LIAJHOKAFPH.vertical + BENNMEADIHC.BIOCKGJNEOP.x + 0.001f) / (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y)));
		num2 = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)num3);
		num = num3;
		float x = (float)BENNMEADIHC.LIAJHOKAFPH.horizontal + (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x) * (float)num2 - BENNMEADIHC.BIOCKGJNEOP.x;
		JDHLHIKLIPN = num;
		PINKCEPEMJI = num2;
		return new Vector2(x, BENNMEADIHC.KFDHPCJLIPL.rect.height);
	}

	private Vector2 MLNBBEOLLAL(int ODCLEJNOGJF)
	{
		int num = 1;
		int num2 = 1;
		float width = BENNMEADIHC.KFDHPCJLIPL.rect.width;
		int num3 = Mathf.Max(1, Mathf.FloorToInt((width - (float)BENNMEADIHC.LIAJHOKAFPH.horizontal + BENNMEADIHC.BIOCKGJNEOP.x + 0.001f) / (BENNMEADIHC.GNPBLFGJKDM.x + BENNMEADIHC.BIOCKGJNEOP.x)));
		num = Mathf.CeilToInt((float)ODCLEJNOGJF / (float)num3);
		num2 = num3;
		float y = (float)BENNMEADIHC.LIAJHOKAFPH.vertical + (BENNMEADIHC.GNPBLFGJKDM.y + BENNMEADIHC.BIOCKGJNEOP.y) * (float)num - BENNMEADIHC.BIOCKGJNEOP.y;
		JDHLHIKLIPN = num;
		PINKCEPEMJI = num2;
		return new Vector2(BENNMEADIHC.KFDHPCJLIPL.rect.width, y);
	}

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return false;
		}
		if (LOMHIJOPGLB.Count == 0)
		{
			return JFDBEBMJNEE <= DINKGKGJAPL * MLBDPKMNIJE;
		}
		using (LinkedList<DPFMLNNIOBG>.Enumerator enumerator = LOMHIJOPGLB.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.FKGCAHLAGBP == JFDBEBMJNEE;
			}
		}
		return false;
	}

	public void GDHKJHHKLAN(int JFDBEBMJNEE)
	{
		LFEFDKKJLMD CS_0024_003C_003E8__locals3 = new LFEFDKKJLMD();
		CS_0024_003C_003E8__locals3.index = JFDBEBMJNEE;
		int num = -1;
		using (IEnumerator<DPFMLNNIOBG> enumerator = LOMHIJOPGLB.Where((DPFMLNNIOBG virtualListItemExNew) => virtualListItemExNew.FKGCAHLAGBP == CS_0024_003C_003E8__locals3.index).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current.MPNDBHLEIEH;
			}
		}
		if (num < 0 || num >= OGIACBIKDNO)
		{
			return;
		}
		OONLPLPJHMF oONLPLPJHMF = FJCKKPPFOEF.get_Item(num);
		if (oONLPLPJHMF != null)
		{
			if (BENNMEADIHC.PLPAJEHLGFB == null)
			{
				UnityEngine.Debug.LogError("You should assign itemRenderer first!!!");
			}
			else
			{
				BENNMEADIHC.PLPAJEHLGFB(CS_0024_003C_003E8__locals3.index, oONLPLPJHMF);
			}
		}
	}

	[IteratorStateMachine(typeof(IFIFPFGLOLP))]
	private IEnumerator IBEKIMBBLHJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IFIFPFGLOLP(0)
		{
			_003C_003E4__this = this
		};
	}

	private void GALJGCEAGHK(RectTransform ODKMBEEDKME, Vector2 HIBJHKBGELE, Vector2 MICLJJNHJEA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Not a type handle*/;
		}
		/*Error near IL_0023: Read out of bounds.*/;
	}

	private Vector2 MHPPCIHFNBN(int ODCLEJNOGJF)
	{
		if (BENNMEADIHC.EBIJOMFBNKF)
		{
			return JGGPIHGDODB(ODCLEJNOGJF);
		}
		return MLNBBEOLLAL(ODCLEJNOGJF);
	}

	public void OOBMAFNFHCM()
	{
		for (int num = FJCKKPPFOEF.Count - 1; num >= 0; num--)
		{
			if (FJCKKPPFOEF.get_Item(num) == null)
			{
				FJCKKPPFOEF.RemoveAt(num);
			}
		}
		if (BENNMEADIHC.KFDHPCJLIPL != null)
		{
			Vector2 vector = CADAPIANACE();
			DINKGKGJAPL = (int)vector.x;
			MLBDPKMNIJE = (int)vector.y;
			if (BENNMEADIHC.EBIJOMFBNKF)
			{
				DINKGKGJAPL++;
			}
			else
			{
				MLBDPKMNIJE++;
			}
		}
		if (BENNMEADIHC.FCMKJABEDAA != null)
		{
			NIOGHGCMGNP();
		}
		EOGOLICEBPL();
	}
}

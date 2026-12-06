using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class LIFJEFBPDHB : IALDMMBIMPE
{
	public enum JACIEJLJMFE
	{
		None,
		FadeIn,
		Loop,
		FadeOut
	}

	[CompilerGenerated]
	private sealed class EIPNEHLDKEO
	{
		public List<IKPMJFDLGPG> events;

		public bool first;

		public LIFJEFBPDHB _003C_003E4__this;

		public Action startfadin;

		public Action _003C_003E9__1;

		public Action<object> _003C_003E9__4;

		internal void NJPCHLFLCGO()
		{
			_003C_003E4__this.DFOBPOCANOG.gameObject.SetActive(value: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
			{
				EMLJGLOALJA(MHHHCLCGEPJ: false);
				_003C_003E4__this.FOEJCEAPBLP = true;
				startfadin();
			});
		}

		public EIPNEHLDKEO()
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

		internal void JEHLGKLFLBG(object o)
		{
			EMLJGLOALJA(MHHHCLCGEPJ: false);
			_003C_003E4__this.FOEJCEAPBLP = true;
			startfadin();
		}

		internal void OBKHAGLIBMB()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000045u, events);
		}

		internal void HKPHHLBJEKE()
		{
			if ((events != null) & first)
			{
				CHJKJFJFAFM fCMKJABEDAA = new CHJKJFJFAFM
				{
					DMLAAAJAFLL = new object[2]
					{
						IDNKDAHDCBA.GlobalEvent,
						events.get_Item(events.Count - 1)
					}
				};
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
				new OKJKJNMNNEL(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1000045u, events);
				}).DKFGGMGIDHM(IHFBLBCKPEO.DzMainTipsDialog);
			}
			_003C_003E4__this.CFPOIAAOJIE?.SetActive(value: true);
			_003C_003E4__this.OGCABNIPLNF = _003C_003E4__this.HDAEDPACDOO;
			_003C_003E4__this.AEDFEGIBPCN = JACIEJLJMFE.FadeIn;
		}
	}

	[CompilerGenerated]
	private sealed class KKILIHBFKAN
	{
		public Action OnStopTimeline;

		internal void FHHBGOEKAKL(PlayableDirector d)
		{
			OnStopTimeline();
		}

		public KKILIHBFKAN()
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

	private const uint MANOKPFAKIF = 1u;

	private const uint LDBBKMOBDGO = 2u;

	private const uint GMCKAFNJEHI = 0u;

	private const uint CCLEMBCPENM = 1u;

	private EGOAELNFEAF GJJJEEDDBJJ;

	private JACIEJLJMFE AEDFEGIBPCN;

	private float OGCABNIPLNF;

	private bool KLBIPBKEJBD;

	private GameObject CFPOIAAOJIE;

	private float HDAEDPACDOO;

	private GameObject PKLKNOCCJBM;

	private float MFFFLFFMEKK;

	private GameObject CKJGMEMJEIG;

	private float MKNABCFNJPM;

	private PlayableDirector DFOBPOCANOG;

	private bool FOEJCEAPBLP = true;

	private GameObject AJJMADBHFKH;

	protected override bool GGCMJEPFFIN => true;

	protected override void PKEDDPLDIPM()
	{
		KLBIPBKEJBD = true;
		CFPOIAAOJIE?.SetActive(value: false);
		PKLKNOCCJBM?.SetActive(value: false);
		CKJGMEMJEIG?.SetActive(value: false);
	}

	protected override void DOOCCEOCFCO()
	{
		CFPOIAAOJIE = JGOGJFLPJGC(GJJJEEDDBJJ.IAMENHDEMIP, KKBBOCJAIJI.transform);
		HDAEDPACDOO = (float)GJJJEEDDBJJ.KPKBNIBCGDG / 1000f;
		PKLKNOCCJBM = JGOGJFLPJGC(GJJJEEDDBJJ.BKLEIEODNOG, KKBBOCJAIJI.transform);
		MFFFLFFMEKK = (float)GJJJEEDDBJJ.GLMEBAIDNEG / 1000f;
		CKJGMEMJEIG = JGOGJFLPJGC(GJJJEEDDBJJ.BLECEBJLBJG, KKBBOCJAIJI.transform);
		MKNABCFNJPM = (float)GJJJEEDDBJJ.EJGBGOIIMDD / 1000f;
		GameObject gameObject = JGOGJFLPJGC(GJJJEEDDBJJ.DFIBHFFIEDF, AJJMADBHFKH.transform);
		if (gameObject != null)
		{
			DFOBPOCANOG = gameObject.GetComponent<PlayableDirector>();
			if (!string.IsNullOrEmpty(GJJJEEDDBJJ.HJPKHCJENDI))
			{
				DFOBPOCANOG.transform.position = GJJJEEDDBJJ.HJPKHCJENDI.DABFGEAIMIC();
			}
		}
	}

	private void HDIKBDOIMDB()
	{
		if (AEDFEGIBPCN == JACIEJLJMFE.FadeIn && !(OGCABNIPLNF > 0f))
		{
			FOHMGNFHFHM();
		}
	}

	public void JJJECMIPOME(List<IKPMJFDLGPG> JPNKHDOIHPA = null, bool LAPECPONGPF = false)
	{
		EIPNEHLDKEO CS_0024_003C_003E8__locals21 = new EIPNEHLDKEO();
		CS_0024_003C_003E8__locals21.events = JPNKHDOIHPA;
		CS_0024_003C_003E8__locals21.first = LAPECPONGPF;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.startfadin = () =>
		{
			if ((CS_0024_003C_003E8__locals21.events != null) & CS_0024_003C_003E8__locals21.first)
			{
				CHJKJFJFAFM fCMKJABEDAA = new CHJKJFJFAFM
				{
					DMLAAAJAFLL = new object[2]
					{
						IDNKDAHDCBA.GlobalEvent,
						CS_0024_003C_003E8__locals21.events.get_Item(CS_0024_003C_003E8__locals21.events.Count - 1)
					}
				};
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
				new OKJKJNMNNEL(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1000045u, CS_0024_003C_003E8__locals21.events);
				}).DKFGGMGIDHM(IHFBLBCKPEO.DzMainTipsDialog);
			}
			CS_0024_003C_003E8__locals21._003C_003E4__this.CFPOIAAOJIE?.SetActive(value: true);
			CS_0024_003C_003E8__locals21._003C_003E4__this.OGCABNIPLNF = CS_0024_003C_003E8__locals21._003C_003E4__this.HDAEDPACDOO;
			CS_0024_003C_003E8__locals21._003C_003E4__this.AEDFEGIBPCN = JACIEJLJMFE.FadeIn;
		};
		if ((DFOBPOCANOG != null) & CS_0024_003C_003E8__locals21.first)
		{
			KKILIHBFKAN CS_0024_003C_003E8__locals18 = new KKILIHBFKAN();
			FOEJCEAPBLP = false;
			DFOBPOCANOG.gameObject.SetActive(value: true);
			EMLJGLOALJA(MHHHCLCGEPJ: true);
			CS_0024_003C_003E8__locals18.OnStopTimeline = () =>
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.DFOBPOCANOG.gameObject.SetActive(value: false);
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
				{
					EMLJGLOALJA(MHHHCLCGEPJ: false);
					CS_0024_003C_003E8__locals21._003C_003E4__this.FOEJCEAPBLP = true;
					CS_0024_003C_003E8__locals21.startfadin();
				});
			};
			DFOBPOCANOG.stopped += (PlayableDirector d) =>
			{
				CS_0024_003C_003E8__locals18.OnStopTimeline();
			};
		}
		else
		{
			CS_0024_003C_003E8__locals21.startfadin();
		}
	}

	protected override void KMOJODPFGFL()
	{
		KLBIPBKEJBD = true;
		CFPOIAAOJIE?.SetActive(value: false);
		PKLKNOCCJBM?.SetActive(value: false);
		CKJGMEMJEIG?.SetActive(value: false);
		DFOBPOCANOG?.gameObject?.SetActive(value: false);
	}

	private GameObject JGOGJFLPJGC(string LJOKKHADJFE, Transform OKGEOMLLOJE)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public static void EMLJGLOALJA(bool MHHHCLCGEPJ)
	{
		if (MHHHCLCGEPJ)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, !MHHHCLCGEPJ, CPNPJMDIHLD.GlobalEventTimeLine);
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, !MHHHCLCGEPJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, !MHHHCLCGEPJ, PJEPAAIAIOC.IEJKCDBPJPD.DzGlobalEventCameraEffect);
	}

	private void FOHMGNFHFHM()
	{
		CFPOIAAOJIE?.SetActive(value: false);
		PKLKNOCCJBM?.SetActive(value: true);
		OGCABNIPLNF = MFFFLFFMEKK;
		AEDFEGIBPCN = JACIEJLJMFE.Loop;
	}

	public void DKGOMEIOOGF()
	{
		_ = AEDFEGIBPCN;
		_ = 2;
		PKLKNOCCJBM?.SetActive(value: false);
		CKJGMEMJEIG?.SetActive(value: true);
		OGCABNIPLNF = MKNABCFNJPM;
		AEDFEGIBPCN = JACIEJLJMFE.FadeOut;
	}

	private void PPKCJHNCFEP()
	{
		if (AEDFEGIBPCN == JACIEJLJMFE.FadeOut && !(OGCABNIPLNF > 0f))
		{
			CKJGMEMJEIG?.SetActive(value: false);
			OGCABNIPLNF = 0f;
			AEDFEGIBPCN = JACIEJLJMFE.None;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		if (AEDFEGIBPCN != JACIEJLJMFE.None && !KLBIPBKEJBD && FOEJCEAPBLP)
		{
			OGCABNIPLNF -= Time.deltaTime;
			HDIKBDOIMDB();
			MGLDMBDLMFD();
			PPKCJHNCFEP();
		}
	}

	public LIFJEFBPDHB(uint EBIKBKEKOHI, GameObject GHOGAOMOFMP, GameObject NMDINBAFLMM)
		: base(GHOGAOMOFMP)
	{
		GJJJEEDDBJJ = LKPKEOCIFAI.LBNPNDDIDMJ.GetDataById(EBIKBKEKOHI);
		AJJMADBHFKH = NMDINBAFLMM;
	}

	protected override void DGCKKEKHJLD()
	{
		KLBIPBKEJBD = false;
		uint value;
		if (AEDFEGIBPCN == JACIEJLJMFE.None || AEDFEGIBPCN == JACIEJLJMFE.FadeOut)
		{
			CNMIIGPMJFL();
		}
		else if (GJJJEEDDBJJ.MOPIPNMLBHN.TryGetValue(2u, out value))
		{
			switch (value)
			{
			case 0u:
				JJJECMIPOME();
				break;
			case 1u:
				FOHMGNFHFHM();
				break;
			}
		}
		else
		{
			FOHMGNFHFHM();
		}
	}

	private void CNMIIGPMJFL()
	{
		CFPOIAAOJIE?.SetActive(value: false);
		PKLKNOCCJBM?.SetActive(value: false);
		CKJGMEMJEIG?.SetActive(value: false);
		AEDFEGIBPCN = JACIEJLJMFE.None;
		OGCABNIPLNF = 0f;
	}

	protected override void PPDFDNHBAIB()
	{
		if (DFOBPOCANOG != null && DFOBPOCANOG.gameObject != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DFOBPOCANOG.gameObject);
			DFOBPOCANOG = null;
		}
		if (CFPOIAAOJIE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CFPOIAAOJIE);
			CFPOIAAOJIE = null;
		}
		if (PKLKNOCCJBM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PKLKNOCCJBM);
			PKLKNOCCJBM = null;
		}
		if (CKJGMEMJEIG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CKJGMEMJEIG);
			CKJGMEMJEIG = null;
		}
	}

	protected override void ANBLLGBNHCE()
	{
		KLBIPBKEJBD = false;
		if (AEDFEGIBPCN == JACIEJLJMFE.None || AEDFEGIBPCN == JACIEJLJMFE.FadeOut)
		{
			CNMIIGPMJFL();
		}
		else
		{
			if (!GJJJEEDDBJJ.MOPIPNMLBHN.ContainsKey(1u))
			{
				return;
			}
			if (GJJJEEDDBJJ.MOPIPNMLBHN.TryGetValue(1u, out var value))
			{
				switch (value)
				{
				case 0u:
					JJJECMIPOME();
					break;
				case 1u:
					FOHMGNFHFHM();
					break;
				}
			}
			else
			{
				FOHMGNFHFHM();
			}
		}
	}

	private void MGLDMBDLMFD()
	{
		if (AEDFEGIBPCN == JACIEJLJMFE.Loop && MFFFLFFMEKK != 0f && !(OGCABNIPLNF > 0f))
		{
			DKGOMEIOOGF();
		}
	}
}

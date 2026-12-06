using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBJDEGNKNAB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IJBCKGEAIHL
	{
		public OOKAFHJKHIG IONAIAOHHCM;

		public IJBCKGEAIHL()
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

	private interface FJOHKGCPBAJ
	{
		void CFHIPHDPNFF(int JFDBEBMJNEE);

		void EMIPHNEDBMN();

		int NNEFJKEMBGN();

		int PJJCOGOOAJD();

		void BNMIMODLHDJ();

		bool MKBACBHADCP();

		void FJCKNDEFDKB();

		void LHHHPBKIBJF(int JFDBEBMJNEE, DHPEJMNLJEJ OIAPNLFMIFI);
	}

	private class IFONIKIHLOK : FJOHKGCPBAJ
	{
		private readonly JBJDEGNKNAB KFCFDPDGOLJ;

		private bool OAIHJPNBFFN;

		private bool LINJKDLCAAK;

		private List<uint> ILJFEAPINCG = new List<uint>();

		private List<uint> MFHJHHELMPK = new List<uint>();

		private List<GJOMMAPEEJA> AEHOBKJIEPP = new List<GJOMMAPEEJA>();

		private void PPKMODNHKAE()
		{
			KFCFDPDGOLJ.BBAHFHJFANH();
			KFCFDPDGOLJ.BNMOEOLNEBJ();
		}

		public IFONIKIHLOK(JBJDEGNKNAB JCEIECIHNLE)
		{
			KFCFDPDGOLJ = JCEIECIHNLE;
			BNPEMEPKKAM();
		}

		public bool MKBACBHADCP()
		{
			GOMIPPIKOOC();
			if (ILJFEAPINCG.Count != MFHJHHELMPK.Count)
			{
				return true;
			}
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != MFHJHHELMPK.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}

		public void BNMIMODLHDJ()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(42403u, IGNGPBBMPCD);
		}

		private void BNPEMEPKKAM()
		{
			LKPKEOCIFAI.CDPLEDKJEIA.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.CDPLEDKJEIA.Count; i++)
			{
				GJOMMAPEEJA dataByIndex = LKPKEOCIFAI.CDPLEDKJEIA.GetDataByIndex(i);
				if (dataByIndex != null)
				{
					AEHOBKJIEPP.Add(dataByIndex);
				}
			}
			AEHOBKJIEPP.Sort((GJOMMAPEEJA l, GJOMMAPEEJA r) =>
			{
				bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(l.IDFIBFNELBG);
				bool value = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(r.IDFIBFNELBG);
				int num = -flag.CompareTo(value);
				return (num != 0) ? num : l.CJNEODFGAGP.CompareTo(r.CJNEODFGAGP);
			});
		}

		public int NNEFJKEMBGN()
		{
			int num = 0;
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != 0)
				{
					num++;
				}
			}
			return num;
		}

		public int PJJCOGOOAJD()
		{
			return LKPKEOCIFAI.EBONOGLMHLD.NOGMBAJNEGD;
		}

		private void GOMIPPIKOOC()
		{
			if (LINJKDLCAAK)
			{
				return;
			}
			LINJKDLCAAK = true;
			ILJFEAPINCG.Clear();
			MFHJHHELMPK.Clear();
			int num = LKPKEOCIFAI.EBONOGLMHLD.NOGMBAJNEGD;
			for (int i = 0; i < num; i++)
			{
				uint num2 = Singleton<JEPOOGBMJDN>.Instance.NLENICMJPLD(OOKAFHJKHIG.LobbyAppearance, i);
				if (num2 != 0)
				{
					ILJFEAPINCG.Add(num2);
					MFHJHHELMPK.Add(num2);
				}
			}
		}

		public void CFHIPHDPNFF(int JFDBEBMJNEE)
		{
			GJOMMAPEEJA gJOMMAPEEJA = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			uint num = gJOMMAPEEJA.IHCHOJFOAAJ;
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)gJOMMAPEEJA.IDFIBFNELBG))
			{
				return;
			}
			GOMIPPIKOOC();
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == num)
				{
					ILJFEAPINCG.RemoveAt(i);
					PPKMODNHKAE();
					return;
				}
			}
			if (ILJFEAPINCG.Count < PJJCOGOOAJD())
			{
				ILJFEAPINCG.Add(num);
				PPKMODNHKAE();
				return;
			}
			for (int j = 0; j < ILJFEAPINCG.Count - 1; j++)
			{
				ILJFEAPINCG.set_Item(j, ILJFEAPINCG.get_Item(j + 1));
			}
			ILJFEAPINCG.set_Item(ILJFEAPINCG.Count - 1, num);
			PPKMODNHKAE();
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, DHPEJMNLJEJ OIAPNLFMIFI)
		{
			GJOMMAPEEJA gJOMMAPEEJA = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			FJMDJCBCFCA fJMDJCBCFCA = Singleton<JEPOOGBMJDN>.Instance.IEGICNFCCLO(gJOMMAPEEJA.IHCHOJFOAAJ);
			OIAPNLFMIFI.KGBBLPKBKJL(JFDBEBMJNEE, gJOMMAPEEJA.LOFOELMBDBM.EFBNCCHMFCE, (fJMDJCBCFCA != null) ? fJMDJCBCFCA.NHCKKABBGNA() : HOMJKCMHFCE.OEFJKLGKDEC(631022));
			int num = GGDJOOBCLKP(gJOMMAPEEJA.IHCHOJFOAAJ);
			OIAPNLFMIFI.OCJHPGDFPFE(num >= 0, num);
			OIAPNLFMIFI.ILNKJDLPCLL(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(gJOMMAPEEJA.IDFIBFNELBG));
		}

		private int GGDJOOBCLKP(uint IHCHOJFOAAJ)
		{
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == IHCHOJFOAAJ)
				{
					return i;
				}
			}
			return -1;
		}

		public void FJCKNDEFDKB()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(42403u, IGNGPBBMPCD);
			GOMIPPIKOOC();
			if (!OAIHJPNBFFN)
			{
				OAIHJPNBFFN = true;
				Singleton<JEPOOGBMJDN>.Instance.GFEFCADBFKJ(OOKAFHJKHIG.LobbyAppearance);
			}
			KFCFDPDGOLJ.MLDNCHNFIML(AEHOBKJIEPP.Count);
		}

		private void IGNGPBBMPCD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((OOKAFHJKHIG)IHIJNGMLPPK.NGKDJOAJPGD == OOKAFHJKHIG.LobbyAppearance)
			{
				KFCFDPDGOLJ.BBAHFHJFANH();
			}
		}

		public void EMIPHNEDBMN()
		{
			GOMIPPIKOOC();
			List<uint> list = new List<uint>(PJJCOGOOAJD());
			for (int i = 0; i < PJJCOGOOAJD(); i++)
			{
				list.Add((i < ILJFEAPINCG.Count) ? ILJFEAPINCG.get_Item(i) : 0u);
			}
			Singleton<JEPOOGBMJDN>.Instance.FNBCPEOMFMK(OOKAFHJKHIG.LobbyAppearance, list);
		}
	}

	private class FGKGBFLNKCM : FJOHKGCPBAJ
	{
		private readonly JBJDEGNKNAB KFCFDPDGOLJ;

		private bool OAIHJPNBFFN;

		private bool LINJKDLCAAK;

		private List<uint> ILJFEAPINCG = new List<uint>();

		private List<uint> MFHJHHELMPK = new List<uint>();

		private List<PIDBCHENEFP> AEHOBKJIEPP = new List<PIDBCHENEFP>();

		public void EMIPHNEDBMN()
		{
			GOMIPPIKOOC();
			List<uint> list = new List<uint>(PJJCOGOOAJD());
			for (int i = 0; i < PJJCOGOOAJD(); i++)
			{
				list.Add((i < ILJFEAPINCG.Count) ? ILJFEAPINCG.get_Item(i) : 0u);
			}
			Singleton<JEPOOGBMJDN>.Instance.FNBCPEOMFMK(OOKAFHJKHIG.LobbyGameplay, list);
		}

		private int GGDJOOBCLKP(uint IHCHOJFOAAJ)
		{
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == IHCHOJFOAAJ)
				{
					return i;
				}
			}
			return -1;
		}

		public void BNMIMODLHDJ()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(42403u, IGNGPBBMPCD);
		}

		public void FJCKNDEFDKB()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(42403u, IGNGPBBMPCD);
			GOMIPPIKOOC();
			if (!OAIHJPNBFFN)
			{
				OAIHJPNBFFN = true;
				Singleton<JEPOOGBMJDN>.Instance.GFEFCADBFKJ(OOKAFHJKHIG.LobbyGameplay);
			}
			KFCFDPDGOLJ.MLDNCHNFIML(AEHOBKJIEPP.Count);
		}

		private void IGNGPBBMPCD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((OOKAFHJKHIG)IHIJNGMLPPK.NGKDJOAJPGD == OOKAFHJKHIG.LobbyGameplay)
			{
				KFCFDPDGOLJ.BBAHFHJFANH();
			}
		}

		public int PJJCOGOOAJD()
		{
			return LKPKEOCIFAI.EBONOGLMHLD.MLNLEJLGIKF;
		}

		private void BNPEMEPKKAM()
		{
			LKPKEOCIFAI.ODKEIMNIOHP.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.ODKEIMNIOHP.Count; i++)
			{
				PIDBCHENEFP dataByIndex = LKPKEOCIFAI.ODKEIMNIOHP.GetDataByIndex(i);
				if (dataByIndex != null)
				{
					AEHOBKJIEPP.Add(dataByIndex);
				}
			}
			AEHOBKJIEPP.Sort((PIDBCHENEFP l, PIDBCHENEFP r) =>
			{
				bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(l.IDFIBFNELBG);
				bool value = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(r.IDFIBFNELBG);
				int num = -flag.CompareTo(value);
				return (num != 0) ? num : l.CJNEODFGAGP.CompareTo(r.CJNEODFGAGP);
			});
		}

		private void PPKMODNHKAE()
		{
			KFCFDPDGOLJ.BBAHFHJFANH();
			KFCFDPDGOLJ.BNMOEOLNEBJ();
		}

		public int NNEFJKEMBGN()
		{
			int num = 0;
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != 0)
				{
					num++;
				}
			}
			return num;
		}

		public FGKGBFLNKCM(JBJDEGNKNAB JCEIECIHNLE)
		{
			KFCFDPDGOLJ = JCEIECIHNLE;
			BNPEMEPKKAM();
		}

		private void GOMIPPIKOOC()
		{
			if (LINJKDLCAAK)
			{
				return;
			}
			LINJKDLCAAK = true;
			ILJFEAPINCG.Clear();
			MFHJHHELMPK.Clear();
			int num = LKPKEOCIFAI.EBONOGLMHLD.MLNLEJLGIKF;
			for (int i = 0; i < num; i++)
			{
				uint num2 = Singleton<JEPOOGBMJDN>.Instance.NLENICMJPLD(OOKAFHJKHIG.LobbyGameplay, i);
				if (num2 != 0)
				{
					ILJFEAPINCG.Add(num2);
					MFHJHHELMPK.Add(num2);
				}
			}
		}

		public void CFHIPHDPNFF(int JFDBEBMJNEE)
		{
			PIDBCHENEFP pIDBCHENEFP = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			uint num = pIDBCHENEFP.IHCHOJFOAAJ;
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)pIDBCHENEFP.IDFIBFNELBG))
			{
				return;
			}
			GOMIPPIKOOC();
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == num)
				{
					ILJFEAPINCG.RemoveAt(i);
					PPKMODNHKAE();
					return;
				}
			}
			if (ILJFEAPINCG.Count < PJJCOGOOAJD())
			{
				ILJFEAPINCG.Add(num);
				PPKMODNHKAE();
				return;
			}
			for (int j = 0; j < ILJFEAPINCG.Count - 1; j++)
			{
				ILJFEAPINCG.set_Item(j, ILJFEAPINCG.get_Item(j + 1));
			}
			ILJFEAPINCG.set_Item(ILJFEAPINCG.Count - 1, num);
			PPKMODNHKAE();
		}

		public bool MKBACBHADCP()
		{
			GOMIPPIKOOC();
			if (ILJFEAPINCG.Count != MFHJHHELMPK.Count)
			{
				return true;
			}
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != MFHJHHELMPK.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, DHPEJMNLJEJ OIAPNLFMIFI)
		{
			PIDBCHENEFP pIDBCHENEFP = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			PHJELCIFNDC pHJELCIFNDC = Singleton<JEPOOGBMJDN>.Instance.MONPJELGJDK(pIDBCHENEFP.IHCHOJFOAAJ);
			OIAPNLFMIFI.KGBBLPKBKJL(JFDBEBMJNEE, pIDBCHENEFP.LOFOELMBDBM.EFBNCCHMFCE, (pHJELCIFNDC != null) ? pHJELCIFNDC.NHCKKABBGNA() : HOMJKCMHFCE.OEFJKLGKDEC(631022));
			int num = GGDJOOBCLKP(pIDBCHENEFP.IHCHOJFOAAJ);
			OIAPNLFMIFI.OCJHPGDFPFE(num >= 0, num);
			OIAPNLFMIFI.ILNKJDLPCLL(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(pIDBCHENEFP.IDFIBFNELBG));
		}
	}

	private class JJFPMBPJHOJ : FJOHKGCPBAJ
	{
		private readonly JBJDEGNKNAB KFCFDPDGOLJ;

		private bool OAIHJPNBFFN;

		private bool LINJKDLCAAK;

		private List<uint> ILJFEAPINCG = new List<uint>();

		private List<uint> MFHJHHELMPK = new List<uint>();

		private List<AEGAPKJHEHC> AEHOBKJIEPP = new List<AEGAPKJHEHC>();

		public int PJJCOGOOAJD()
		{
			return LKPKEOCIFAI.EBONOGLMHLD.ADMACNDLJEF;
		}

		public void FJCKNDEFDKB()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(42403u, IGNGPBBMPCD);
			GOMIPPIKOOC();
			if (!OAIHJPNBFFN)
			{
				OAIHJPNBFFN = true;
				Singleton<JEPOOGBMJDN>.Instance.GFEFCADBFKJ(OOKAFHJKHIG.Outfit);
			}
			KFCFDPDGOLJ.MLDNCHNFIML(AEHOBKJIEPP.Count);
		}

		private void BNPEMEPKKAM()
		{
			LKPKEOCIFAI.JNFGLGOINLH.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.JNFGLGOINLH.Count; i++)
			{
				AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
				if (dataByIndex != null)
				{
					AEHOBKJIEPP.Add(dataByIndex);
				}
			}
			AEHOBKJIEPP.Sort((AEGAPKJHEHC l, AEGAPKJHEHC r) => l.IHCHOJFOAAJ.CompareTo(r.IHCHOJFOAAJ));
		}

		private int GGDJOOBCLKP(uint IHCHOJFOAAJ)
		{
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == IHCHOJFOAAJ)
				{
					return i;
				}
			}
			return -1;
		}

		private void GOMIPPIKOOC()
		{
			if (LINJKDLCAAK)
			{
				return;
			}
			LINJKDLCAAK = true;
			ILJFEAPINCG.Clear();
			MFHJHHELMPK.Clear();
			int num = LKPKEOCIFAI.EBONOGLMHLD.ADMACNDLJEF;
			for (int i = 0; i < num; i++)
			{
				uint num2 = Singleton<JEPOOGBMJDN>.Instance.NLENICMJPLD(OOKAFHJKHIG.Outfit, i);
				if (num2 != 0)
				{
					ILJFEAPINCG.Add(num2);
					MFHJHHELMPK.Add(num2);
				}
			}
		}

		public void BNMIMODLHDJ()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(42403u, IGNGPBBMPCD);
		}

		public JJFPMBPJHOJ(JBJDEGNKNAB JCEIECIHNLE)
		{
			KFCFDPDGOLJ = JCEIECIHNLE;
			BNPEMEPKKAM();
		}

		public bool MKBACBHADCP()
		{
			GOMIPPIKOOC();
			if (ILJFEAPINCG.Count != MFHJHHELMPK.Count)
			{
				return true;
			}
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != MFHJHHELMPK.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}

		public void CFHIPHDPNFF(int JFDBEBMJNEE)
		{
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(45001))
			{
				return;
			}
			uint num = AEHOBKJIEPP.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ;
			GOMIPPIKOOC();
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == num)
				{
					ILJFEAPINCG.RemoveAt(i);
					PPKMODNHKAE();
					return;
				}
			}
			if (ILJFEAPINCG.Count < PJJCOGOOAJD())
			{
				ILJFEAPINCG.Add(num);
				PPKMODNHKAE();
				return;
			}
			for (int j = 0; j < ILJFEAPINCG.Count - 1; j++)
			{
				ILJFEAPINCG.set_Item(j, ILJFEAPINCG.get_Item(j + 1));
			}
			ILJFEAPINCG.set_Item(ILJFEAPINCG.Count - 1, num);
			PPKMODNHKAE();
		}

		public void EMIPHNEDBMN()
		{
			GOMIPPIKOOC();
			List<uint> list = new List<uint>(PJJCOGOOAJD());
			for (int i = 0; i < PJJCOGOOAJD(); i++)
			{
				list.Add((i < ILJFEAPINCG.Count) ? ILJFEAPINCG.get_Item(i) : 0u);
			}
			Singleton<JEPOOGBMJDN>.Instance.FNBCPEOMFMK(OOKAFHJKHIG.Outfit, list);
		}

		public int NNEFJKEMBGN()
		{
			int num = 0;
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != 0)
				{
					num++;
				}
			}
			return num;
		}

		private void IGNGPBBMPCD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((OOKAFHJKHIG)IHIJNGMLPPK.NGKDJOAJPGD == OOKAFHJKHIG.Outfit)
			{
				KFCFDPDGOLJ.BBAHFHJFANH();
			}
		}

		private void PPKMODNHKAE()
		{
			KFCFDPDGOLJ.BBAHFHJFANH();
			KFCFDPDGOLJ.BNMOEOLNEBJ();
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, DHPEJMNLJEJ OIAPNLFMIFI)
		{
			AEGAPKJHEHC aEGAPKJHEHC = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			HEPGNBJCPGC hEPGNBJCPGC = Singleton<JEPOOGBMJDN>.Instance.NJJHBGMNDDL(aEGAPKJHEHC.IHCHOJFOAAJ);
			OIAPNLFMIFI.CBKICLDCDOF(JFDBEBMJNEE, aEGAPKJHEHC.LOFOELMBDBM.EFBNCCHMFCE, hEPGNBJCPGC.HAFOHHCEFDG());
			int num = GGDJOOBCLKP(aEGAPKJHEHC.IHCHOJFOAAJ);
			OIAPNLFMIFI.OCJHPGDFPFE(num >= 0, num);
			OIAPNLFMIFI.ILNKJDLPCLL(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(45001u));
		}
	}

	private class FJMIBHDGHFC : FJOHKGCPBAJ
	{
		private readonly JBJDEGNKNAB KFCFDPDGOLJ;

		private bool OAIHJPNBFFN;

		private bool LINJKDLCAAK;

		private List<uint> ILJFEAPINCG = new List<uint>();

		private List<uint> MFHJHHELMPK = new List<uint>();

		private List<DGPFFLHFHMA> AEHOBKJIEPP = new List<DGPFFLHFHMA>();

		public void BNMIMODLHDJ()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(42403u, IGNGPBBMPCD);
		}

		public FJMIBHDGHFC(JBJDEGNKNAB JCEIECIHNLE)
		{
			KFCFDPDGOLJ = JCEIECIHNLE;
			BNPEMEPKKAM();
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, DHPEJMNLJEJ OIAPNLFMIFI)
		{
			DGPFFLHFHMA dGPFFLHFHMA = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			MNCGBMBKFPH mNCGBMBKFPH = Singleton<JEPOOGBMJDN>.Instance.PFMDLJPNECD(dGPFFLHFHMA.IHCHOJFOAAJ);
			OIAPNLFMIFI.KGBBLPKBKJL(JFDBEBMJNEE, dGPFFLHFHMA.LOFOELMBDBM.EFBNCCHMFCE, (mNCGBMBKFPH != null) ? mNCGBMBKFPH.NHCKKABBGNA() : HOMJKCMHFCE.OEFJKLGKDEC(631022));
			int num = GGDJOOBCLKP(dGPFFLHFHMA.IHCHOJFOAAJ);
			OIAPNLFMIFI.OCJHPGDFPFE(num >= 0, num);
			OIAPNLFMIFI.ILNKJDLPCLL(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dGPFFLHFHMA.IDFIBFNELBG));
		}

		public bool MKBACBHADCP()
		{
			GOMIPPIKOOC();
			if (ILJFEAPINCG.Count != MFHJHHELMPK.Count)
			{
				return true;
			}
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != MFHJHHELMPK.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}

		private void IGNGPBBMPCD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((OOKAFHJKHIG)IHIJNGMLPPK.NGKDJOAJPGD == OOKAFHJKHIG.Regular)
			{
				KFCFDPDGOLJ.BBAHFHJFANH();
			}
		}

		public int PJJCOGOOAJD()
		{
			return LKPKEOCIFAI.EBONOGLMHLD.CLIHPIGGHPK;
		}

		public int NNEFJKEMBGN()
		{
			int num = 0;
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) != 0)
				{
					num++;
				}
			}
			return num;
		}

		private void GOMIPPIKOOC()
		{
			if (LINJKDLCAAK)
			{
				return;
			}
			LINJKDLCAAK = true;
			ILJFEAPINCG.Clear();
			MFHJHHELMPK.Clear();
			int num = LKPKEOCIFAI.EBONOGLMHLD.CLIHPIGGHPK;
			for (int i = 0; i < num; i++)
			{
				uint num2 = Singleton<JEPOOGBMJDN>.Instance.NLENICMJPLD(OOKAFHJKHIG.Regular, i);
				if (num2 != 0)
				{
					ILJFEAPINCG.Add(num2);
					MFHJHHELMPK.Add(num2);
				}
			}
		}

		public void CFHIPHDPNFF(int JFDBEBMJNEE)
		{
			DGPFFLHFHMA dGPFFLHFHMA = AEHOBKJIEPP.get_Item(JFDBEBMJNEE);
			uint num = dGPFFLHFHMA.IHCHOJFOAAJ;
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)dGPFFLHFHMA.IDFIBFNELBG))
			{
				return;
			}
			GOMIPPIKOOC();
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == num)
				{
					ILJFEAPINCG.RemoveAt(i);
					PPKMODNHKAE();
					return;
				}
			}
			if (ILJFEAPINCG.Count < PJJCOGOOAJD())
			{
				ILJFEAPINCG.Add(num);
				PPKMODNHKAE();
				return;
			}
			for (int j = 0; j < ILJFEAPINCG.Count - 1; j++)
			{
				ILJFEAPINCG.set_Item(j, ILJFEAPINCG.get_Item(j + 1));
			}
			ILJFEAPINCG.set_Item(ILJFEAPINCG.Count - 1, num);
			PPKMODNHKAE();
		}

		private int GGDJOOBCLKP(uint IHCHOJFOAAJ)
		{
			for (int i = 0; i < ILJFEAPINCG.Count; i++)
			{
				if (ILJFEAPINCG.get_Item(i) == IHCHOJFOAAJ)
				{
					return i;
				}
			}
			return -1;
		}

		private void BNPEMEPKKAM()
		{
			LKPKEOCIFAI.PGKHPIHIMGP.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.PGKHPIHIMGP.Count; i++)
			{
				DGPFFLHFHMA dataByIndex = LKPKEOCIFAI.PGKHPIHIMGP.GetDataByIndex(i);
				if (dataByIndex != null)
				{
					AEHOBKJIEPP.Add(dataByIndex);
				}
			}
			AEHOBKJIEPP.Sort((DGPFFLHFHMA l, DGPFFLHFHMA r) =>
			{
				bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(l.IDFIBFNELBG);
				bool value = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(r.IDFIBFNELBG);
				int num = -flag.CompareTo(value);
				return (num != 0) ? num : l.CJNEODFGAGP.CompareTo(r.CJNEODFGAGP);
			});
		}

		public void FJCKNDEFDKB()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(42403u, IGNGPBBMPCD);
			GOMIPPIKOOC();
			if (!OAIHJPNBFFN)
			{
				OAIHJPNBFFN = true;
				Singleton<JEPOOGBMJDN>.Instance.GFEFCADBFKJ(OOKAFHJKHIG.Regular);
			}
			KFCFDPDGOLJ.MLDNCHNFIML(AEHOBKJIEPP.Count);
		}

		public void EMIPHNEDBMN()
		{
			GOMIPPIKOOC();
			List<uint> list = new List<uint>(PJJCOGOOAJD());
			for (int i = 0; i < PJJCOGOOAJD(); i++)
			{
				list.Add((i < ILJFEAPINCG.Count) ? ILJFEAPINCG.get_Item(i) : 0u);
			}
			Singleton<JEPOOGBMJDN>.Instance.FNBCPEOMFMK(OOKAFHJKHIG.Regular, list);
		}

		private void PPKMODNHKAE()
		{
			KFCFDPDGOLJ.BBAHFHJFANH();
			KFCFDPDGOLJ.BNMOEOLNEBJ();
		}
	}

	private OOKAFHJKHIG JPGKOMGEPOB;

	private FJOHKGCPBAJ COKMPBFLFLM;

	private Dictionary<OOKAFHJKHIG, AGOFPLGPKPD> KMMFAPHPICP = new Dictionary<OOKAFHJKHIG, AGOFPLGPKPD>();

	private Dictionary<OOKAFHJKHIG, FJOHKGCPBAJ> OJLCPGNCBED = new Dictionary<OOKAFHJKHIG, FJOHKGCPBAJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private Button GDAFPBPJKPG;

	private ScrollListChild EGDLMFKGAEN;

	private SuperGridScrollerController JBOBDDPIHMG;

	private Text JNIFLDMOINM;

	private Text OGHONKOAJKK;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		JCGFCEMNDJF(OOKAFHJKHIG.Regular);
		JCGFCEMNDJF(OOKAFHJKHIG.Outfit);
		JCGFCEMNDJF(OOKAFHJKHIG.LobbyGameplay);
		JCGFCEMNDJF(OOKAFHJKHIG.LobbyAppearance);
		OOKAFHJKHIG jFDBEBMJNEE = OOKAFHJKHIG.Regular;
		if (MMCIMBBDCPD.CEGOMBCLFEM is IJBCKGEAIHL iJBCKGEAIHL)
		{
			jFDBEBMJNEE = iJBCKGEAIHL.IONAIAOHHCM;
		}
		BECFNICINEF(jFDBEBMJNEE);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42402u, LFDKMKICPPL);
	}

	private void KBCIIHNKBBK(OOKAFHJKHIG EPCAPMFKLCA)
	{
		foreach (KeyValuePair<OOKAFHJKHIG, FJOHKGCPBAJ> item in OJLCPGNCBED)
		{
			item.Value.BNMIMODLHDJ();
		}
		if (OJLCPGNCBED.TryGetValue(EPCAPMFKLCA, out var value))
		{
			value.FJCKNDEFDKB();
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		JBOBDDPIHMG.FNDPOPNPFMI = GMEFNBIMCGK;
		JBOBDDPIHMG.PLPAJEHLGFB = LHHHPBKIBJF;
		Singleton<MessageSystemEx>.Instance.AddListener(42402u, LFDKMKICPPL);
	}

	private void BBAHFHJFANH()
	{
		List<LoopGridViewItem> list = JBOBDDPIHMG.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (loopGridViewItem.GHBBPPICJHA)
			{
				LHHHPBKIBJF(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}

	private void MLDNCHNFIML(int CCFNJIAIHMB)
	{
		JBOBDDPIHMG.FHFAPLPACHG(CCFNJIAIHMB);
		JBOBDDPIHMG.OOBMAFNFHCM();
		JBOBDDPIHMG.HCGEOCMKBIB();
	}

	public JBJDEGNKNAB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void BECFNICINEF(OOKAFHJKHIG JFDBEBMJNEE)
	{
		if (JPGKOMGEPOB != OOKAFHJKHIG.None)
		{
			KMMFAPHPICP.get_Item(JPGKOMGEPOB).FDCCAGAIPBJ(GFDABLKFBKG: false);
			COKMPBFLFLM.BNMIMODLHDJ();
		}
		JPGKOMGEPOB = JFDBEBMJNEE;
		COKMPBFLFLM = LHKFPFCHOKM(JPGKOMGEPOB);
		COKMPBFLFLM.FJCKNDEFDKB();
		KMMFAPHPICP.get_Item(JPGKOMGEPOB).FDCCAGAIPBJ(GFDABLKFBKG: true);
		switch (JPGKOMGEPOB)
		{
		case OOKAFHJKHIG.Regular:
			JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(631027);
			break;
		case OOKAFHJKHIG.Outfit:
			JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(631028);
			break;
		case OOKAFHJKHIG.LobbyGameplay:
			JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(631029);
			break;
		case OOKAFHJKHIG.LobbyAppearance:
			JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(631030);
			break;
		}
		BNMOEOLNEBJ();
	}

	private bool MKBACBHADCP()
	{
		foreach (KeyValuePair<OOKAFHJKHIG, FJOHKGCPBAJ> item in OJLCPGNCBED)
		{
			if (item.Value.MKBACBHADCP())
			{
				return true;
			}
		}
		return false;
	}

	protected override void FALCDMCOLAO()
	{
		COKMPBFLFLM?.BNMIMODLHDJ();
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		NHEKPBLPFAF();
		OBBAHOMKLNP();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EGDLMFKGAEN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Tab");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		OGHONKOAJKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectResult");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	private void BNMOEOLNEBJ()
	{
		if (COKMPBFLFLM != null)
		{
			OGHONKOAJKK.text = $"{COKMPBFLFLM.NNEFJKEMBGN()}/{COKMPBFLFLM.PJJCOGOOAJD()}";
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (Singleton<JEPOOGBMJDN>.Instance.FEJCBJNNDLJ())
		{
			OBBAHOMKLNP();
		}
		else if (MKBACBHADCP())
		{
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(631034), Singleton<JEPOOGBMJDN>.Instance.IBGBELEDEPN(), OBBAHOMKLNP, null, EIEFPGOLEPL: true, Singleton<JEPOOGBMJDN>.Instance.CHKJNDJGGJJ(), 64);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void NHEKPBLPFAF()
	{
		foreach (KeyValuePair<OOKAFHJKHIG, FJOHKGCPBAJ> item in OJLCPGNCBED)
		{
			item.Value.EMIPHNEDBMN();
		}
	}

	private void JCGFCEMNDJF(OOKAFHJKHIG EPCAPMFKLCA)
	{
		FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN
		{
			JGHOMMNALCB = (int)EPCAPMFKLCA,
			BPNKIHNBAED = HNCAGCBCKOL
		};
		switch (EPCAPMFKLCA)
		{
		case OOKAFHJKHIG.Regular:
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(631014);
			break;
		case OOKAFHJKHIG.Outfit:
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(631015);
			break;
		case OOKAFHJKHIG.LobbyGameplay:
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(631016);
			break;
		case OOKAFHJKHIG.LobbyAppearance:
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(631017);
			break;
		}
		AGOFPLGPKPD value = new AGOFPLGPKPD(EGDLMFKGAEN.JBJILGPFMHJ() as RectTransform, fADFLBJMJCN);
		KMMFAPHPICP.Add(EPCAPMFKLCA, value);
	}

	private FJOHKGCPBAJ LHKFPFCHOKM(OOKAFHJKHIG EPCAPMFKLCA)
	{
		if (OJLCPGNCBED.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value;
		}
		switch (EPCAPMFKLCA)
		{
		case OOKAFHJKHIG.Regular:
			value = new FJMIBHDGHFC(this);
			break;
		case OOKAFHJKHIG.Outfit:
			value = new JJFPMBPJHOJ(this);
			break;
		case OOKAFHJKHIG.LobbyGameplay:
			value = new FGKGBFLNKCM(this);
			break;
		case OOKAFHJKHIG.LobbyAppearance:
			value = new IFONIKIHLOK(this);
			break;
		}
		if (value != null)
		{
			OJLCPGNCBED.Add(EPCAPMFKLCA, value);
		}
		return value;
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		DHPEJMNLJEJ dHPEJMNLJEJ = (DHPEJMNLJEJ)(OIAPNLFMIFI.DMLAAAJAFLL = new DHPEJMNLJEJ(OIAPNLFMIFI.HEBBAPGFALO));
		dHPEJMNLJEJ.BIAOPJMJOEO(CFHIPHDPNFF);
	}

	private void LFDKMKICPPL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BNMOEOLNEBJ();
	}

	private void HNCAGCBCKOL(int JFDBEBMJNEE)
	{
		BECFNICINEF((OOKAFHJKHIG)JFDBEBMJNEE);
		KBCIIHNKBBK((OOKAFHJKHIG)JFDBEBMJNEE);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is DHPEJMNLJEJ oIAPNLFMIFI)
		{
			COKMPBFLFLM?.LHHHPBKIBJF(JFDBEBMJNEE, oIAPNLFMIFI);
		}
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE)
	{
		COKMPBFLFLM?.CFHIPHDPNFF(JFDBEBMJNEE);
	}
}

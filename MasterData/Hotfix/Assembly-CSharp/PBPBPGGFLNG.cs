using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBPBPGGFLNG
{
	[CompilerGenerated]
	private sealed class AKJIAAPOFFG
	{
		public PBPBPGGFLNG _003C_003E4__this;

		public GIMEHLNLOIK data;

		internal void AHJGIHDPLNG(GameObject x)
		{
			_003C_003E4__this.FJNHIPFPBME(data);
		}

		internal void IONALCKIEOG(object x)
		{
			if (_003C_003E4__this.FDIOMGCEDLC == 1)
			{
				_003C_003E4__this.EKGKGMEMMGK.color = new Color(26f / 255f, 44f / 255f, 0.2f, 178f / 255f);
				_003C_003E4__this.LPDKPOJDDBP.SetBool("Bool", value: false);
			}
			else
			{
				_003C_003E4__this.EKGKGMEMMGK.color = new Color(26f / 255f, 44f / 255f, 0.2f, 76f / 255f);
				_003C_003E4__this.LPDKPOJDDBP.SetBool("Bool", value: true);
			}
		}

		public AKJIAAPOFFG()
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
	private sealed class APPMDOHKFBD
	{
		public KeyValuePair<uint, uint> kvPair;

		internal void PAFDINKFOHP()
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(kvPair.Key), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		public APPMDOHKFBD()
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
	private sealed class OGDPEAKDAKL
	{
		public PBPBPGGFLNG _003C_003E4__this;

		public GIMEHLNLOIK data;

		public Action callback;

		public Action action;

		public FPMEMJGMAJF _003C_003E9__6;

		internal void BBAMFBFBDNH(object x)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)data.LEEOJJADBJO);
		}

		internal void LOKKMHDBDCJ()
		{
			object[] lCHDHKPOFMB = new object[2] { data, callback };
			if (data.NLCEOGLCJCH == "Audio")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordAudioDialog, lCHDHKPOFMB);
			}
			else if (data.NLCEOGLCJCH == "Paper")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordPaperDialog, lCHDHKPOFMB);
			}
			else if (data.NLCEOGLCJCH == "Video")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordVideoDialog, lCHDHKPOFMB);
			}
			else if (data.NLCEOGLCJCH == "Electron")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordElectronDialog, lCHDHKPOFMB);
			}
			uint num = data.NIGNAOPNOIE;
			uint bHOGADKFOCF = data.IHCHOJFOAAJ;
			bool mLAEJJNBIAI = !Singleton<DMDCDBLCFBL>.Instance.CBFFGJBCBBD(data.IHCHOJFOAAJ);
			LJJFLDCEHKI dataById = LKPKEOCIFAI.MFIKFGPFJCI.GetDataById(num);
			if (dataById.PAPJDGEPNMB == 1)
			{
				if (_003C_003E4__this.EJMAAGHHKMO == null)
				{
					_003C_003E4__this.EJMAAGHHKMO = new CMNLPPBPOIC();
				}
				_003C_003E4__this.EJMAAGHHKMO.EHHDIGMOFAA(num, bHOGADKFOCF, mLAEJJNBIAI);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.SecretPlotLog, null, _003C_003E4__this.EJMAAGHHKMO);
			}
			else if (dataById.PAPJDGEPNMB == 2)
			{
				if (_003C_003E4__this.JOFFDDBEPHC == null)
				{
					_003C_003E4__this.JOFFDDBEPHC = new LHEDDEBEBAC();
				}
				_003C_003E4__this.JOFFDDBEPHC.EHHDIGMOFAA(num, bHOGADKFOCF, mLAEJJNBIAI);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EchoPlotLog, null, _003C_003E4__this.JOFFDDBEPHC);
			}
		}

		public OGDPEAKDAKL()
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

		internal void KNJEGMAOOIJ(object x)
		{
			Singleton<DMDCDBLCFBL>.Instance.POMCGIMDENO(data.IHCHOJFOAAJ, (int ret) =>
			{
				if (ret == -1000001)
				{
					action();
				}
			});
		}

		internal void GFDENDHFMFN(int ret)
		{
			if (ret == -1000001)
			{
				action();
			}
		}

		internal void GDHJNKMCGEE()
		{
			if (_003C_003E4__this.PAPJDGEPNMB == 1)
			{
				if (Singleton<DMDCDBLCFBL>.Instance.GNKPJIPFPOD.ContainsKey(data.KCIPJFKDOHH))
				{
					if (!Singleton<DMDCDBLCFBL>.Instance.GNKPJIPFPOD[data.KCIPJFKDOHH].BFNMHCFDELN)
					{
						Singleton<DMDCDBLCFBL>.Instance.EMLCKELMCLC(data.KCIPJFKDOHH, (int ret) =>
						{
							_ = 4;
							/*Error near IL_0001: Unknown opcode: 0xEF*/;
						});
					}
				}
				else
				{
					Singleton<DMDCDBLCFBL>.Instance.EMLCKELMCLC(data.KCIPJFKDOHH, (int ret) =>
					{
						_ = 4;
						/*Error near IL_0001: Unknown opcode: 0xEF*/;
					});
				}
			}
			else
			{
				Singleton<DMDCDBLCFBL>.Instance.HEMKFAFMACI(data.IHCHOJFOAAJ, 1);
			}
		}
	}

	private int PAPJDGEPNMB;

	private List<MJHJCPICCOD> AOKBLENKION = new List<MJHJCPICCOD>();

	private CMNLPPBPOIC EJMAAGHHKMO;

	private LHEDDEBEBAC JOFFDDBEPHC;

	private int FDIOMGCEDLC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image HAAHLFKGIDB;

	private Text MDPHBEDHNFI;

	private Text LACNGGCMDIO;

	private Text ECJMJJDKMEG;

	private RectTransform DLKGNKNFGEA;

	private Text PCDAIGGMDHP;

	private RectTransform OFPDPBEDCCG;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private ScrollListChild HJACHMMDFAL;

	private GFButton AFFJFCLCPBI;

	private Image EKGKGMEMMGK;

	private Animator LPDKPOJDDBP;

	public void PKBKGFGNFBL(GIMEHLNLOIK DMLAAAJAFLL, int PAPJDGEPNMB, int ENDKNKGGBEG)
	{
		AKJIAAPOFFG CS_0024_003C_003E8__locals23 = new AKJIAAPOFFG();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.data = DMLAAAJAFLL;
		FDIOMGCEDLC = 0;
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals23.data.LOLMNEAPMIO);
		LACNGGCMDIO.text = "0" + CS_0024_003C_003E8__locals23.data.HDLBLNMJEIF;
		ECJMJJDKMEG.text = CS_0024_003C_003E8__locals23.data.FGEANDDHBBM.EFBNCCHMFCE;
		this.PAPJDGEPNMB = PAPJDGEPNMB;
		string fMEGPAFPPMG = $"ArchivesCenter/Icon_ArchivesCenter_Record_{CS_0024_003C_003E8__locals23.data.PAPJDGEPNMB}";
		HAAHLFKGIDB.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB(fMEGPAFPPMG);
		if (PAPJDGEPNMB == 1)
		{
			uint num = Singleton<DMDCDBLCFBL>.Instance.NJHBDOOBKEF(CS_0024_003C_003E8__locals23.data.KCIPJFKDOHH);
			if (ENDKNKGGBEG < num)
			{
				FDIOMGCEDLC = 1;
				DLKGNKNFGEA.gameObject.SetActive(value: false);
				OFPDPBEDCCG.gameObject.SetActive(value: false);
			}
			else if (ENDKNKGGBEG == num)
			{
				FDIOMGCEDLC = 2;
				LACNGGCMDIO.text = "";
				ECJMJJDKMEG.text = "";
				foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals23.data.GOHLAPNFOGC)
				{
					uint key = item.Key;
					uint value = item.Value;
					OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(key);
					if (oIJFLKHENML != null)
					{
						GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(oIJFLKHENML.IHCHOJFOAAJ);
						ALECGJNLLNK.text = value.ToString();
						break;
					}
				}
				List<KeyValuePair<uint, uint>> list = HNPDKPBBNJF.FIDGINLLBEO(CS_0024_003C_003E8__locals23.data.AGIAEBKPEIM);
				for (int i = 0; i < list.Count; i++)
				{
					APPMDOHKFBD CS_0024_003C_003E8__locals16 = new APPMDOHKFBD();
					CS_0024_003C_003E8__locals16.kvPair = list.get_Item(i);
					MJHJCPICCOD mJHJCPICCOD;
					if (AOKBLENKION.Count > i)
					{
						mJHJCPICCOD = AOKBLENKION.get_Item(i);
					}
					else
					{
						mJHJCPICCOD = new MJHJCPICCOD(HJACHMMDFAL.GHHMGPGKEBD());
						AOKBLENKION.Add(mJHJCPICCOD);
					}
					mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals16.kvPair.Key), (int)CS_0024_003C_003E8__locals16.kvPair.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
					{
						NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals16.kvPair.Key), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
					}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				}
				DLKGNKNFGEA.gameObject.SetActive(value: false);
				OFPDPBEDCCG.gameObject.SetActive(value: true);
			}
			else
			{
				LACNGGCMDIO.text = "";
				ECJMJJDKMEG.text = "";
				PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(110052);
				DLKGNKNFGEA.gameObject.SetActive(value: true);
				OFPDPBEDCCG.gameObject.SetActive(value: false);
			}
		}
		else
		{
			OFPDPBEDCCG.gameObject.SetActive(value: false);
			if (Singleton<KILGDGPEMBF>.Instance.EOFBELJJFLN(CS_0024_003C_003E8__locals23.data.AKLDKDNDKIP))
			{
				DLKGNKNFGEA.gameObject.SetActive(value: false);
				FDIOMGCEDLC = 1;
			}
			else
			{
				LACNGGCMDIO.text = "";
				ECJMJJDKMEG.text = "";
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals23.data.AKLDKDNDKIP);
				if (dataById != null)
				{
					PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(110053), dataById.CLPIBAHMDDP);
				}
				DLKGNKNFGEA.gameObject.SetActive(value: true);
			}
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object x) =>
		{
			if (CS_0024_003C_003E8__locals23._003C_003E4__this.FDIOMGCEDLC == 1)
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.EKGKGMEMMGK.color = new Color(26f / 255f, 44f / 255f, 0.2f, 178f / 255f);
				CS_0024_003C_003E8__locals23._003C_003E4__this.LPDKPOJDDBP.SetBool("Bool", value: false);
			}
			else
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.EKGKGMEMMGK.color = new Color(26f / 255f, 44f / 255f, 0.2f, 76f / 255f);
				CS_0024_003C_003E8__locals23._003C_003E4__this.LPDKPOJDDBP.SetBool("Bool", value: true);
			}
		});
		MHCKECCEIAH.DCCGIKDBLPO(AFFJFCLCPBI.gameObject).onClick = (GameObject x) =>
		{
			CS_0024_003C_003E8__locals23._003C_003E4__this.FJNHIPFPBME(CS_0024_003C_003E8__locals23.data);
		};
	}

	public void FJNHIPFPBME(GIMEHLNLOIK DMLAAAJAFLL)
	{
		OGDPEAKDAKL CS_0024_003C_003E8__locals35 = new OGDPEAKDAKL();
		CS_0024_003C_003E8__locals35._003C_003E4__this = this;
		CS_0024_003C_003E8__locals35.data = DMLAAAJAFLL;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals35.callback = () =>
		{
			if (CS_0024_003C_003E8__locals35._003C_003E4__this.PAPJDGEPNMB == 1)
			{
				if (Singleton<DMDCDBLCFBL>.Instance.GNKPJIPFPOD.ContainsKey(CS_0024_003C_003E8__locals35.data.KCIPJFKDOHH))
				{
					if (!Singleton<DMDCDBLCFBL>.Instance.GNKPJIPFPOD[CS_0024_003C_003E8__locals35.data.KCIPJFKDOHH].BFNMHCFDELN)
					{
						Singleton<DMDCDBLCFBL>.Instance.EMLCKELMCLC(CS_0024_003C_003E8__locals35.data.KCIPJFKDOHH, (int ret) =>
						{
							_ = 4;
							/*Error near IL_0001: Unknown opcode: 0xEF*/;
						});
					}
				}
				else
				{
					Singleton<DMDCDBLCFBL>.Instance.EMLCKELMCLC(CS_0024_003C_003E8__locals35.data.KCIPJFKDOHH, (int ret) =>
					{
						_ = 4;
						/*Error near IL_0001: Unknown opcode: 0xEF*/;
					});
				}
			}
			else
			{
				Singleton<DMDCDBLCFBL>.Instance.HEMKFAFMACI(CS_0024_003C_003E8__locals35.data.IHCHOJFOAAJ, 1);
			}
		};
		CS_0024_003C_003E8__locals35.action = () =>
		{
			object[] lCHDHKPOFMB = new object[2] { CS_0024_003C_003E8__locals35.data, CS_0024_003C_003E8__locals35.callback };
			if (CS_0024_003C_003E8__locals35.data.NLCEOGLCJCH == "Audio")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordAudioDialog, lCHDHKPOFMB);
			}
			else if (CS_0024_003C_003E8__locals35.data.NLCEOGLCJCH == "Paper")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordPaperDialog, lCHDHKPOFMB);
			}
			else if (CS_0024_003C_003E8__locals35.data.NLCEOGLCJCH == "Video")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordVideoDialog, lCHDHKPOFMB);
			}
			else if (CS_0024_003C_003E8__locals35.data.NLCEOGLCJCH == "Electron")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordElectronDialog, lCHDHKPOFMB);
			}
			uint num3 = CS_0024_003C_003E8__locals35.data.NIGNAOPNOIE;
			uint bHOGADKFOCF = CS_0024_003C_003E8__locals35.data.IHCHOJFOAAJ;
			bool mLAEJJNBIAI = !Singleton<DMDCDBLCFBL>.Instance.CBFFGJBCBBD(CS_0024_003C_003E8__locals35.data.IHCHOJFOAAJ);
			LJJFLDCEHKI dataById3 = LKPKEOCIFAI.MFIKFGPFJCI.GetDataById(num3);
			if (dataById3.PAPJDGEPNMB == 1)
			{
				if (CS_0024_003C_003E8__locals35._003C_003E4__this.EJMAAGHHKMO == null)
				{
					CS_0024_003C_003E8__locals35._003C_003E4__this.EJMAAGHHKMO = new CMNLPPBPOIC();
				}
				CS_0024_003C_003E8__locals35._003C_003E4__this.EJMAAGHHKMO.EHHDIGMOFAA(num3, bHOGADKFOCF, mLAEJJNBIAI);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.SecretPlotLog, null, CS_0024_003C_003E8__locals35._003C_003E4__this.EJMAAGHHKMO);
			}
			else if (dataById3.PAPJDGEPNMB == 2)
			{
				if (CS_0024_003C_003E8__locals35._003C_003E4__this.JOFFDDBEPHC == null)
				{
					CS_0024_003C_003E8__locals35._003C_003E4__this.JOFFDDBEPHC = new LHEDDEBEBAC();
				}
				CS_0024_003C_003E8__locals35._003C_003E4__this.JOFFDDBEPHC.EHHDIGMOFAA(num3, bHOGADKFOCF, mLAEJJNBIAI);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EchoPlotLog, null, CS_0024_003C_003E8__locals35._003C_003E4__this.JOFFDDBEPHC);
			}
		};
		if (FDIOMGCEDLC == 0)
		{
			if (PAPJDGEPNMB == 1)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110052));
			}
			else if (CS_0024_003C_003E8__locals35.data.LEEOJJADBJO != 0)
			{
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals35.data.AKLDKDNDKIP);
				string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(110054), dataById.CLPIBAHMDDP);
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals35.data.LEEOJJADBJO);
				});
			}
		}
		else if (FDIOMGCEDLC == 2)
		{
			uint num = 0u;
			uint num2 = 0u;
			using (IEnumerator<KeyValuePair<uint, uint>> enumerator = CS_0024_003C_003E8__locals35.data.GOHLAPNFOGC.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<uint, uint> current = enumerator.Current;
					num = current.Key;
					num2 = current.Value;
				}
			}
			string format = HOMJKCMHFCE.OEFJKLGKDEC(110017);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			string fCMKJABEDAA2 = string.Format(format, num2, dataById2.MOLMKCBPIAH.EFBNCCHMFCE);
			if (Singleton<DMDCDBLCFBL>.Instance.JPBLLJBJIAI(CS_0024_003C_003E8__locals35.data.GOHLAPNFOGC))
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA2, null, (object x) =>
				{
					Singleton<DMDCDBLCFBL>.Instance.POMCGIMDENO(CS_0024_003C_003E8__locals35.data.IHCHOJFOAAJ, (int ret) =>
					{
						if (ret == -1000001)
						{
							CS_0024_003C_003E8__locals35.action();
						}
					});
				});
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), dataById2.MOLMKCBPIAH.EFBNCCHMFCE));
			}
		}
		else
		{
			CS_0024_003C_003E8__locals35.action();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PBPBPGGFLNG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HAAHLFKGIDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoryIcon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LACNGGCMDIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoryName");
		ECJMJJDKMEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoryDesc");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		OFPDPBEDCCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanLock");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Item");
		AFFJFCLCPBI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterRecordItemV2");
		EKGKGMEMMGK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Dot");
		LPDKPOJDDBP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterRecordItemV2");
	}

	public void MHEEICBDOEE()
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class LPLPFHDNJHM : global::IDMLPJNFGGC<LPLPFHDNJHM>
{
	[CompilerGenerated]
	private sealed class LAPJNFCOHFI
	{
		public LPLPFHDNJHM _003C_003E4__this;

		public uint activityId;

		public uint[] taskId;

		internal void CMAKMACDFEK(int code)
		{
			if (code != -1000001 || !_003C_003E4__this.ACAKOMIPAOM.TryGetValue(activityId, out var value))
			{
				return;
			}
			uint num = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(activityId).HFECNFHCGGM;
			uint num2 = 0u;
			for (int i = 0; i < taskId.Length; i++)
			{
				uint num3 = taskId[i];
				PPINCBMOFCF dataById = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(num3);
				for (int j = 0; j < dataById.OHFFKFNEOPP.OMLJOLDNBOE.Count; j++)
				{
					uint num4 = dataById.OHFFKFNEOPP.OMLJOLDNBOE[j];
					uint num5 = dataById.OHFFKFNEOPP.DNKINNAGKKE[j];
					if (num4 == num)
					{
						num2 += num5;
					}
				}
			}
			value.AOBPJKFHAIG += num2;
		}

		public LAPJNFCOHFI()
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
	private sealed class PLIGHPHBKGM
	{
		public LPLPFHDNJHM _003C_003E4__this;

		public uint activityId;

		public uint rewardId;

		public uint count;

		internal void LPMKJIODECL(int code)
		{
			if (code == -1000001 && _003C_003E4__this.ACAKOMIPAOM.TryGetValue(activityId, out var value))
			{
				if (value.AHAJGMLIJFK.ContainsKey(rewardId))
				{
					value.AHAJGMLIJFK[rewardId] += count;
				}
				else
				{
					value.AHAJGMLIJFK[rewardId] = count;
				}
			}
		}

		public PLIGHPHBKGM()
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
	private sealed class IPJPPAAILDO
	{
		public LPLPFHDNJHM _003C_003E4__this;

		public uint activityId;

		public IBHIMAKAALD rewardConfig;

		public IPJPPAAILDO()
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

		internal void FNAILAINILM(int code)
		{
			if (code == -1000001)
			{
				if (_003C_003E4__this.ACAKOMIPAOM.TryGetValue(activityId, out var value))
				{
					uint key = rewardConfig.BHCDDPHECBE;
					value.ANLJJJONNAE[key] = true;
				}
				_003C_003E4__this.LPMJBJNIIGE();
			}
		}
	}

	private MapField<uint, EDAKMOCIJEB> ACAKOMIPAOM = new MapField<uint, EDAKMOCIJEB>();

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Ruby";
	}

	private void IHOBHCIEHKM(HKLGAGBMCAJ IHIJNGMLPPK)
	{
		uint key = IHIJNGMLPPK.KPHCPDGPJBC;
		if (IHIJNGMLPPK.ANLJJJONNAE == null)
		{
			return;
		}
		if (ACAKOMIPAOM.TryGetValue(key, out var value))
		{
			foreach (KeyValuePair<uint, bool> item in IHIJNGMLPPK.ANLJJJONNAE)
			{
				if (value.ANLJJJONNAE.ContainsKey(item.Key))
				{
					value.ANLJJJONNAE[item.Key] = item.Value;
				}
				else
				{
					value.ANLJJJONNAE.Add(item.Key, item.Value);
				}
			}
		}
		LPMJBJNIIGE();
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void HIEEPMPIBJD()
	{
	}

	public bool PNJMLOEBPNM(uint BBADBPKMNDA, out uint JOCLPKEJGPM, out uint HIDMHKCBMGC)
	{
		JOCLPKEJGPM = 0u;
		HIDMHKCBMGC = 1u;
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FDEJKKOCCLC.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			if (value.NFFLFNBGKKK >= repeatedField.Count)
			{
				JOCLPKEJGPM = HIDMHKCBMGC;
				return true;
			}
			uint num = value.AOOBBHEKDOD;
			uint num2 = 0u;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num3 = repeatedField[i];
				IBHIMAKAALD dataById = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(num3);
				if (value.NFFLFNBGKKK == dataById.PGEGCPLKGHO)
				{
					num -= dataById.NNNKHEPCNNJ;
					num2 = dataById.BJHIGAPDGBP;
				}
				if (dataById.BHCDDPHECBE - value.NFFLFNBGKKK == 1)
				{
					IBHIMAKAALD dataById2 = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(num2);
					JOCLPKEJGPM = num;
					HIDMHKCBMGC = dataById.NNNKHEPCNNJ - dataById2.NNNKHEPCNNJ;
					return false;
				}
			}
		}
		return false;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public void GIHDLJJCEOL(uint BBADBPKMNDA, uint[] HNPMAKOFEGO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LAPJNFCOHFI CS_0024_003C_003E8__locals9 = new LAPJNFCOHFI();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals9.taskId = HNPMAKOFEGO;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int code) =>
		{
			if (code == -1000001 && CS_0024_003C_003E8__locals9._003C_003E4__this.ACAKOMIPAOM.TryGetValue(CS_0024_003C_003E8__locals9.activityId, out var value))
			{
				uint num = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(CS_0024_003C_003E8__locals9.activityId).HFECNFHCGGM;
				uint num2 = 0u;
				for (int i = 0; i < CS_0024_003C_003E8__locals9.taskId.Length; i++)
				{
					uint num3 = CS_0024_003C_003E8__locals9.taskId[i];
					PPINCBMOFCF dataById = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(num3);
					for (int j = 0; j < dataById.OHFFKFNEOPP.OMLJOLDNBOE.Count; j++)
					{
						uint num4 = dataById.OHFFKFNEOPP.OMLJOLDNBOE[j];
						uint num5 = dataById.OHFFKFNEOPP.DNKINNAGKKE[j];
						if (num4 == num)
						{
							num2 += num5;
						}
					}
				}
				value.AOBPJKFHAIG += num2;
			}
		}));
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.RubyShop, CS_0024_003C_003E8__locals9.taskId, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OJFOEFHADMP>(AFKDMDMGOAJ.MsgScGetRubyShopInfo, PJJMNIDEPBE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CIMIDDOCEIC>(AFKDMDMGOAJ.MsgScRubyShopBuy, EMIOGHDHBPP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HKLGAGBMCAJ>(AFKDMDMGOAJ.MsgScRubyShopClaimAllFavorReward, IHOBHCIEHKM);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, GPGPEGBEEJH);
	}

	public int AAIHDJOMAHD(uint BBADBPKMNDA, uint IKFDAONOKLM)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			EPJBJKIBECE dataById = LKPKEOCIFAI.KIGNLOKNFKC.GetDataById(IKFDAONOKLM);
			if (value.NFFLFNBGKKK < dataById.NIBFIAPHPKH)
			{
				return 0;
			}
			if (GFGAAMNGIGC(BBADBPKMNDA, IKFDAONOKLM) != 0)
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.IPOBONLDKIP.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num = repeatedField[i];
				uint num2 = LKPKEOCIFAI.KIGNLOKNFKC.GetDataById(num).ADMFKLMEHJJ;
				if (value.AHAJGMLIJFK == null || !value.AHAJGMLIJFK.ContainsKey(num) || value.AHAJGMLIJFK[num] < num2)
				{
					return false;
				}
			}
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.FDEJKKOCCLC.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint num3 = repeatedField2[j];
				uint key = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(num3).BHCDDPHECBE;
				if (value.ANLJJJONNAE == null || !value.ANLJJJONNAE.ContainsKey(key) || !value.ANLJJJONNAE[key])
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public float IBCPLGENMOM(uint BBADBPKMNDA)
	{
		PNJMLOEBPNM(BBADBPKMNDA, out var JOCLPKEJGPM, out var HIDMHKCBMGC);
		return (float)JOCLPKEJGPM / (float)HIDMHKCBMGC;
	}

	public string EDKBABOPDHN(uint BBADBPKMNDA, uint JJDBINEHHEK)
	{
		string empty = string.Empty;
		JKKDCJHNIME dataById = LKPKEOCIFAI.FDEJKKOCCLC.GetDataById(BBADBPKMNDA);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint num = dataById.BJHIGAPDGBP[i];
				IBHIMAKAALD dataById2 = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(num);
				if (dataById2.BHCDDPHECBE == JJDBINEHHEK)
				{
					return dataById2.AKGAJHPNPJG.EFBNCCHMFCE;
				}
			}
		}
		return empty;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint LEMMOOEPCDK(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.AOBPJKFHAIG;
		}
		return 0u;
	}

	private void EMIOGHDHBPP(CIMIDDOCEIC BPNAMLNEDMJ)
	{
		uint key = BPNAMLNEDMJ.KPHCPDGPJBC;
		if (ACAKOMIPAOM.TryGetValue(key, out var value))
		{
			value.NFFLFNBGKKK = BPNAMLNEDMJ.NFFLFNBGKKK;
			value.AOOBBHEKDOD = BPNAMLNEDMJ.AOOBBHEKDOD;
		}
		LPMJBJNIIGE();
	}

	public bool FGGHDEDMANB(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			uint num = value.NFFLFNBGKKK;
			for (uint num2 = 1u; num2 <= num; num2++)
			{
				if (value.ANLJJJONNAE == null || !value.ANLJJJONNAE.ContainsKey(num2) || !value.ANLJJJONNAE[num2])
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private void PJJMNIDEPBE(OJFOEFHADMP BPNAMLNEDMJ)
	{
		ACAKOMIPAOM = BPNAMLNEDMJ.MDDPGGNIDBO;
		LPMJBJNIIGE();
	}

	public int LHDFDPMICOG(uint BBADBPKMNDA, uint IKFDAONOKLM)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			IBHIMAKAALD dataById = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(IKFDAONOKLM);
			if (value.NFFLFNBGKKK < dataById.BHCDDPHECBE)
			{
				return 0;
			}
			if (value.ANLJJJONNAE != null && value.ANLJJJONNAE.TryGetValue(dataById.BHCDDPHECBE, out var value2) && value2)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public uint NMOEJPCPDPL(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(34u, IHCHOJFOAAJ);
	}

	public bool GJOKJFIDEND(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			uint num = FILHGMKPEKL(BBADBPKMNDA);
			if (value.AOBPJKFHAIG >= num)
			{
				return false;
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FAHPNFLLEHK.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint iHCHOJFOAAJ = repeatedField[i];
				if (PDGJLOLEHNK(iHCHOJFOAAJ) == 1)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public void EEEMMCLHHHH(uint BBADBPKMNDA, uint IKFDAONOKLM, uint CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLIGHPHBKGM CS_0024_003C_003E8__locals14 = new PLIGHPHBKGM();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals14.rewardId = IKFDAONOKLM;
		CS_0024_003C_003E8__locals14.count = CCFNJIAIHMB;
		BNHJBENAODJ dKMPBDOFJNA = new BNHJBENAODJ
		{
			KPHCPDGPJBC = CS_0024_003C_003E8__locals14.activityId,
			MFBEFLKHIHE = CS_0024_003C_003E8__locals14.rewardId,
			OAHCODMDFPJ = CS_0024_003C_003E8__locals14.count
		};
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int code) =>
		{
			if (code == -1000001 && CS_0024_003C_003E8__locals14._003C_003E4__this.ACAKOMIPAOM.TryGetValue(CS_0024_003C_003E8__locals14.activityId, out var value))
			{
				if (value.AHAJGMLIJFK.ContainsKey(CS_0024_003C_003E8__locals14.rewardId))
				{
					value.AHAJGMLIJFK[CS_0024_003C_003E8__locals14.rewardId] += CS_0024_003C_003E8__locals14.count;
				}
				else
				{
					value.AHAJGMLIJFK[CS_0024_003C_003E8__locals14.rewardId] = CS_0024_003C_003E8__locals14.count;
				}
			}
		}));
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int PDGJLOLEHNK(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(34u, IHCHOJFOAAJ);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OJFOEFHADMP>(AFKDMDMGOAJ.MsgScGetRubyShopInfo, PJJMNIDEPBE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CIMIDDOCEIC>(AFKDMDMGOAJ.MsgScRubyShopBuy, EMIOGHDHBPP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HKLGAGBMCAJ>(AFKDMDMGOAJ.MsgScRubyShopClaimAllFavorReward, IHOBHCIEHKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, GPGPEGBEEJH);
	}

	public void EKHLFLHBOFC(uint BBADBPKMNDA, uint IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IPJPPAAILDO CS_0024_003C_003E8__locals9 = new IPJPPAAILDO();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals9.rewardConfig = LKPKEOCIFAI.OIOPAOCIDED.GetDataById(IKFDAONOKLM);
		PJKNIEPJAFP dKMPBDOFJNA = new PJKNIEPJAFP
		{
			KPHCPDGPJBC = CS_0024_003C_003E8__locals9.activityId,
			NFFLFNBGKKK = CS_0024_003C_003E8__locals9.rewardConfig.BHCDDPHECBE
		};
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int code) =>
		{
			if (code == -1000001)
			{
				if (CS_0024_003C_003E8__locals9._003C_003E4__this.ACAKOMIPAOM.TryGetValue(CS_0024_003C_003E8__locals9.activityId, out var value))
				{
					uint key = CS_0024_003C_003E8__locals9.rewardConfig.BHCDDPHECBE;
					value.ANLJJJONNAE[key] = true;
				}
				CS_0024_003C_003E8__locals9._003C_003E4__this.LPMJBJNIIGE();
			}
		}));
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override void FCJANODCMOJ()
	{
		COHODECDIMP dKMPBDOFJNA = new COHODECDIMP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public uint GFGAAMNGIGC(uint BBADBPKMNDA, uint IKFDAONOKLM)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			EPJBJKIBECE dataById = LKPKEOCIFAI.KIGNLOKNFKC.GetDataById(IKFDAONOKLM);
			uint num = 0u;
			if (value.AHAJGMLIJFK != null && value.AHAJGMLIJFK.TryGetValue(IKFDAONOKLM, out var value2))
			{
				num = value2;
			}
			return dataById.JEOOIECEMAO - num;
		}
		return 0u;
	}

	public void OGNOGMLDIFO(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KMNHLBEFLGE dKMPBDOFJNA = new KMNHLBEFLGE
		{
			KPHCPDGPJBC = BBADBPKMNDA
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint LNKHCIMHILC(uint DBDEDBCFGJI)
	{
		uint num = DBDEDBCFGJI;
		if (PDGJLOLEHNK(num) == 2)
		{
			PPINCBMOFCF dataById = LKPKEOCIFAI.BDLGJJAIIMI.GetDataById(num);
			if (dataById.DMJJLPHPDGF == 0)
			{
				return num;
			}
			num = LNKHCIMHILC(dataById.DMJJLPHPDGF);
		}
		return num;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var _))
		{
			if (GJOKJFIDEND(BBADBPKMNDA))
			{
				return 1u;
			}
			if (FGGHDEDMANB(BBADBPKMNDA))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public bool MOKLFMMHOON(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			uint num = value.AOBPJKFHAIG;
			_ = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(BBADBPKMNDA).HFECNFHCGGM;
			uint num2 = FILHGMKPEKL(BBADBPKMNDA);
			return num >= num2;
		}
		return false;
	}

	public uint FOOABGGIKON(uint BBADBPKMNDA)
	{
		if (ACAKOMIPAOM.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.NFFLFNBGKKK;
		}
		return 1u;
	}

	public uint FILHGMKPEKL(uint BBADBPKMNDA)
	{
		int num = HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(BBADBPKMNDA).HFECNFHCGGM).NLCEOGLCJCH;
		return LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(num).CBEOGLFFEKK;
	}

	public override void PDMONGPIPCG()
	{
	}

	public List<uint> MIMAEPIDBCA(uint BBADBPKMNDA)
	{
		List<uint> list = new List<uint>();
		IBGJMHOLCHI dataById = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return list;
		}
		RepeatedField<uint> repeatedField = dataById.IPMOALBAPEF;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = LNKHCIMHILC(repeatedField[i]);
			if (PDGJLOLEHNK(num) == 1)
			{
				list.Add(num);
			}
		}
		return list;
	}
}

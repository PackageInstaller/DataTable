using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class BJNCIFOPEPI : PBPLEOGBFDJ
{
	public enum PAJBEFAIMDP
	{
		None,
		Start,
		Stamina_Wait,
		Stamina_End,
		Resource_Wait,
		Resource_End,
		Dispatch_Wait,
		Dispatch_End,
		DispatchTotal_Wait,
		DispatchTotal_End
	}

	[CompilerGenerated]
	private sealed class DBCKBJLIPPK
	{
		public Dictionary<uint, GJGNLALBAMG> cmdPlaceIdDic;

		public BJNCIFOPEPI _003C_003E4__this;

		public DBCKBJLIPPK()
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

		internal void DKEKKBDMBMF(int no)
		{
			if (no == -1000001)
			{
				BOFNDGHBIFK.BLDLHGJONNI lCHDHKPOFMB = new BOFNDGHBIFK.BLDLHGJONNI
				{
					BJLHBOGENFC = cmdPlaceIdDic,
					JJKNCOLEFOO = () =>
					{
						_003C_003E4__this.CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
					},
					JLFAEEENNAB = true
				};
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel, lCHDHKPOFMB);
			}
			else
			{
				_003C_003E4__this.CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
			}
		}
	}

	private PAJBEFAIMDP CIILOMNMGMG;

	[CompilerGenerated]
	private void CJPGDNIOPMD()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
	}

	[CompilerGenerated]
	private void EMCPBCDHJOL(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
			})
			{
				AGNDHMKHCAB = true
			};
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
		}
	}

	[CompilerGenerated]
	private void KHPOMPMNANG()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
	}

	private bool AJEPIOGGBCG()
	{
		long count = LKPKEOCIFAI.OFJCGHAMNCD.Count;
		for (int i = 0; i < count; i++)
		{
			MEGDEMDPCHF dataByIndex = LKPKEOCIFAI.OFJCGHAMNCD.GetDataByIndex(i);
			if (!Singleton<MAIACLPCDLN>.Instance.PANCNLGENJB.Contains(dataByIndex.IHCHOJFOAAJ) && Singleton<MAIACLPCDLN>.Instance.ANAJPKPGNII >= dataByIndex.KHBEHFPCPBH)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void LDAFKKLIIAN()
	{
		CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
	}

	[CompilerGenerated]
	private void FCGEIDPGBFK(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
			})
			{
				AGNDHMKHCAB = true
			};
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
		}
	}

	public override void LKOLLIOIEBI()
	{
		if (!BJOCDONIKOC)
		{
			if (CIILOMNMGMG == PAJBEFAIMDP.Start)
			{
				PPGBGPGFFCC();
			}
			if (CIILOMNMGMG == PAJBEFAIMDP.Stamina_End)
			{
				MJDFLCEMHLG();
			}
			if (CIILOMNMGMG == PAJBEFAIMDP.Resource_End)
			{
				OHPDMJOAELD();
			}
			if (CIILOMNMGMG == PAJBEFAIMDP.Dispatch_End)
			{
				OEDGNPNGIAO();
			}
			if (CIILOMNMGMG == PAJBEFAIMDP.DispatchTotal_End)
			{
				DNMJAGKFBKD();
			}
		}
	}

	private void OHPDMJOAELD()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Dispatch_Wait;
		if (MLGJMLKCOJN())
		{
			DBCKBJLIPPK CS_0024_003C_003E8__locals6 = new DBCKBJLIPPK();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			RepeatedField<uint> repeatedField = new RepeatedField<uint>();
			CS_0024_003C_003E8__locals6.cmdPlaceIdDic = new Dictionary<uint, GJGNLALBAMG>();
			List<GJGNLALBAMG> list = Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA;
			for (int i = 0; i < list.Count; i++)
			{
				GJGNLALBAMG gJGNLALBAMG = list.get_Item(i);
				if (gJGNLALBAMG.ANCLLGMIGPE)
				{
					GJGNLALBAMG value = new GJGNLALBAMG(list.get_Item(i));
					CS_0024_003C_003E8__locals6.cmdPlaceIdDic.Add(gJGNLALBAMG.BJHIGAPDGBP, value);
					repeatedField.Add(gJGNLALBAMG.BJHIGAPDGBP);
				}
			}
			Singleton<MAIACLPCDLN>.Instance.LCICALMBHPA(repeatedField, (int no) =>
			{
				if (no == -1000001)
				{
					BOFNDGHBIFK.BLDLHGJONNI lCHDHKPOFMB = new BOFNDGHBIFK.BLDLHGJONNI
					{
						BJLHBOGENFC = CS_0024_003C_003E8__locals6.cmdPlaceIdDic,
						JJKNCOLEFOO = () =>
						{
							CS_0024_003C_003E8__locals6._003C_003E4__this.CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
						},
						JLFAEEENNAB = true
					};
					Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel, lCHDHKPOFMB);
				}
				else
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
				}
			});
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
		}
	}

	private bool OMMMIJMBELF()
	{
		if (Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key != 0 && Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII() > 0)
		{
			return true;
		}
		return false;
	}

	private bool MLGJMLKCOJN()
	{
		foreach (GJGNLALBAMG item in Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA)
		{
			if (item.ANCLLGMIGPE)
			{
				return true;
			}
		}
		return false;
	}

	public override bool IJMABHHNHPM()
	{
		if (!MLGJMLKCOJN() && !ONDDIDBGLED() && !OMMMIJMBELF())
		{
			return AJEPIOGGBCG();
		}
		return true;
	}

	private void PPGBGPGFFCC()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Stamina_Wait;
		int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
		uint num2 = PLNOKHGIEKN.DHHGAJOIBII(101u);
		float a = Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		a = Mathf.Min(a, Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP());
		a = Mathf.Min(a, num2 - num);
		if (a > 0f)
		{
			Singleton<MAIACLPCDLN>.Instance.EGGHFCGLLBO((uint)a, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
					})
					{
						AGNDHMKHCAB = true
					};
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
				}
			});
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
		}
	}

	private void OEDGNPNGIAO()
	{
		CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_Wait;
		if (AJEPIOGGBCG())
		{
			Singleton<MAIACLPCDLN>.Instance.GFIEPNANIBC(null, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
					})
					{
						AGNDHMKHCAB = true
					};
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
				}
			});
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.DispatchTotal_End;
		}
	}

	public override void HEDCNIKFCDC()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Start;
		PPGBGPGFFCC();
	}

	private bool ONDDIDBGLED()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
		uint num2 = PLNOKHGIEKN.DHHGAJOIBII(101u);
		return Mathf.Min(Mathf.Min(Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG(), Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP()), num2 - num) > 0f;
	}

	private void MJDFLCEMHLG()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Resource_Wait;
		if (OMMMIJMBELF())
		{
			uint key = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
			long val = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
			JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(key);
			uint num = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
			val = Math.Min(val, num);
			Singleton<MAIACLPCDLN>.Instance.AMLIBJBLKPP(key, (uint)val, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
					})
					{
						AGNDHMKHCAB = true
					};
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
				}
			});
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.Resource_End;
		}
	}

	[CompilerGenerated]
	private void NIGKDHBBGCH(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
			})
			{
				AGNDHMKHCAB = true
			};
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			CIILOMNMGMG = PAJBEFAIMDP.Stamina_End;
		}
	}

	[CompilerGenerated]
	private void MDIDBMFLLHM()
	{
		CIILOMNMGMG = PAJBEFAIMDP.Dispatch_End;
	}
}

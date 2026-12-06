using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using Google.Protobuf;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using ProtoObject;
using StaticTable;
using UnityEngine;

public class MFLIDGNAOFD
{
	private struct KHNMHAAKMPA
	{
		public FIIHFHDIGBF FJIJPJEHALB;

		public JPKGADFIJAC MLOOJILCKCA;

		public uint JDJEJOHPFIP;
	}

	public class FADPNAGDAOF<T> where T : IMessage<T>, DJNHOCIIBMF
	{
		private const int MNGHDBLJAEE = 5;

		private int LNCLGLGCJCM;

		private bool JODAOJGCOHA;

		private T IAMNDCLKDIB;

		private FPMEMJGMAJF KABDGAPBLMD;

		private FPMEMJGMAJF MJKCBIPCBOM;

		private AJKNCHEJGEA DEPDHNIBCJB;

		public void GCOIBHGFMOC()
		{
			JODAOJGCOHA = true;
			DEPDHNIBCJB.CMDIPCEEPHO();
			DEPDHNIBCJB = null;
		}

		private void MKLLAMMDKLK(object DMLAAAJAFLL)
		{
			Debug.LogError("[战斗协议重新发送]SendMessgage");
			LPODCIIGHID.PJJDODHEOAJ(IAMNDCLKDIB, (int JENJHNLHGFO) =>
			{
				if (!JODAOJGCOHA)
				{
					Debug.LogError("[战斗协议重新发送]errorCode" + JENJHNLHGFO);
					switch (JENJHNLHGFO)
					{
					case -1000002:
						LNCLGLGCJCM--;
						if (LNCLGLGCJCM >= 0)
						{
							KBHDPBACCBG();
							Debug.LogError("[战斗协议重新发送]战斗重新发送请求 " + IAMNDCLKDIB.GetType().Name + " 剩余次数:" + LNCLGLGCJCM);
						}
						else
						{
							Debug.LogError("[战斗协议重新发送]战斗重新发送请求失败 " + IAMNDCLKDIB.GetType().Name);
							MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
						}
						break;
					case -11212:
						MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
						Debug.LogError("[战斗协议重新发送]服务器已经处理过请求 " + IAMNDCLKDIB.GetType().Name);
						break;
					case -1000001:
						KABDGAPBLMD?.Invoke(JENJHNLHGFO);
						Debug.LogError("[战斗协议重新发送]战斗重新发送请求成功 " + IAMNDCLKDIB.GetType().Name);
						break;
					default:
						MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
						Debug.LogError("[战斗协议重新发送]战斗重新发送协议异常 " + JENJHNLHGFO + " " + IAMNDCLKDIB.GetType().Name);
						break;
					}
				}
			});
		}

		public void KBHDPBACCBG()
		{
			Debug.LogError("[战斗协议重新发送]StartReSend");
			if (!JODAOJGCOHA)
			{
				DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, MKLLAMMDKLK);
			}
		}

		[CompilerGenerated]
		private void IBAFOCANJCM(int JENJHNLHGFO)
		{
			if (JODAOJGCOHA)
			{
				return;
			}
			Debug.LogError("[战斗协议重新发送]errorCode" + JENJHNLHGFO);
			switch (JENJHNLHGFO)
			{
			case -1000002:
				LNCLGLGCJCM--;
				if (LNCLGLGCJCM >= 0)
				{
					KBHDPBACCBG();
					Debug.LogError("[战斗协议重新发送]战斗重新发送请求 " + IAMNDCLKDIB.GetType().Name + " 剩余次数:" + LNCLGLGCJCM);
				}
				else
				{
					Debug.LogError("[战斗协议重新发送]战斗重新发送请求失败 " + IAMNDCLKDIB.GetType().Name);
					MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
				}
				break;
			case -11212:
				MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
				Debug.LogError("[战斗协议重新发送]服务器已经处理过请求 " + IAMNDCLKDIB.GetType().Name);
				break;
			case -1000001:
				KABDGAPBLMD?.Invoke(JENJHNLHGFO);
				Debug.LogError("[战斗协议重新发送]战斗重新发送请求成功 " + IAMNDCLKDIB.GetType().Name);
				break;
			default:
				MJKCBIPCBOM?.Invoke(JENJHNLHGFO);
				Debug.LogError("[战斗协议重新发送]战斗重新发送协议异常 " + JENJHNLHGFO + " " + IAMNDCLKDIB.GetType().Name);
				break;
			}
		}

		public FADPNAGDAOF(T DKMPBDOFJNA)
		{
			IAMNDCLKDIB = DKMPBDOFJNA;
			LNCLGLGCJCM = 5;
		}

		public void ECOIGLOGPHH(FPMEMJGMAJF ENBMJDPIGPE, FPMEMJGMAJF HFFCPDACPAH)
		{
			KABDGAPBLMD = ENBMJDPIGPE;
			MJKCBIPCBOM = HFFCPDACPAH;
		}
	}

	[CompilerGenerated]
	private sealed class IAMPNHJCJOO
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public IMMNCBAFDEG resultType;

		public HPBNEGGLNAB resultNext;

		public IAMPNHJCJOO()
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

		internal void KHOLPJJBLID(int errorCode)
		{
			switch (errorCode)
			{
			case -1000002:
			{
				if (_003C_003E4__this.NBHEPGALHGG == null)
				{
					_003C_003E4__this.NBHEPGALHGG = new Dictionary<IMMNCBAFDEG, FADPNAGDAOF<HPBNEGGLNAB>>();
				}
				_003C_003E4__this.NBHEPGALHGG.TryGetValue(resultType, out var value);
				if (value != null)
				{
					value.GCOIBHGFMOC();
					value = null;
				}
				value = new FADPNAGDAOF<HPBNEGGLNAB>(resultNext);
				value.ECOIGLOGPHH(null, (int erCode) =>
				{
					if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
					{
						_003C_003E4__this.BKNMFHHNIBH();
					}
				});
				value.KBHDPBACCBG();
				_003C_003E4__this.NBHEPGALHGG.set_Item(resultType, value);
				Debug.LogError("[战斗结算]ResultNext结算协议发送失败 开始重新发送协议");
				break;
			}
			case -1000001:
				LoggerHelper.Info("[战斗结算]ResultNext战斗结算协议成功");
				break;
			default:
				Debug.LogError("[战斗结算]ResultNext战斗结算协议其他原因失败" + errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					_003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			}
		}

		internal void KDOEGANHHJB(int erCode)
		{
			if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
			{
				_003C_003E4__this.BKNMFHHNIBH();
			}
		}
	}

	[CompilerGenerated]
	private sealed class LAMOIOEIBMA
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public BENEMFHPKDM cmd;

		public FPMEMJGMAJF callback;

		public uint stage_id;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void FGCPDFOMCDL(int erCode)
		{
			_003C_003E4__this.PBOKNIEIKGH(stage_id);
		}

		internal void DENGDOGMHGA(int ret)
		{
			switch (ret)
			{
			case -1000002:
				if (_003C_003E4__this.BMGJABMAOCB != null)
				{
					_003C_003E4__this.BMGJABMAOCB.GCOIBHGFMOC();
					_003C_003E4__this.BMGJABMAOCB = null;
				}
				_003C_003E4__this.BMGJABMAOCB = new FADPNAGDAOF<BENEMFHPKDM>(cmd);
				_003C_003E4__this.BMGJABMAOCB.ECOIGLOGPHH(callback, (int erCode) =>
				{
					_003C_003E4__this.PBOKNIEIKGH(stage_id);
				});
				Debug.LogError("[战斗协议重新发送]开始战斗Start尝试重新发送协议!! " + ret);
				_003C_003E4__this.BMGJABMAOCB.KBHDPBACCBG();
				break;
			case -1000001:
				Singleton<MessageSystemEx>.Instance.SendMessage(301074u, stage_id);
				break;
			default:
				Debug.LogError("[战斗开始Start]开始战斗Start失败!! " + ret);
				_003C_003E4__this.PBOKNIEIKGH(stage_id);
				break;
			}
		}

		public LAMOIOEIBMA()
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
	private sealed class NHDHMHHJCGP
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public NBABNBLDAOI cmd;

		public FPMEMJGMAJF callback;

		public uint stageId;

		internal void BIJHLDEFKDD(int erCode)
		{
			_003C_003E4__this.PBOKNIEIKGH(stageId);
		}

		internal void LGJPKCIELMJ(int ret)
		{
			switch (ret)
			{
			case -1000002:
				if (_003C_003E4__this.EJILLMHPBAN != null)
				{
					_003C_003E4__this.EJILLMHPBAN.GCOIBHGFMOC();
					_003C_003E4__this.EJILLMHPBAN = null;
				}
				_003C_003E4__this.EJILLMHPBAN = new FADPNAGDAOF<NBABNBLDAOI>(cmd);
				_003C_003E4__this.EJILLMHPBAN.ECOIGLOGPHH(callback, (int erCode) =>
				{
					_003C_003E4__this.PBOKNIEIKGH(stageId);
				});
				Debug.LogError("[预部署阵型战斗协议重新发送]预部署阵型尝试重新发送协议!! " + ret);
				_003C_003E4__this.EJILLMHPBAN.KBHDPBACCBG();
				break;
			case -1000001:
				callback?.Invoke(ret);
				break;
			default:
				Debug.LogError("[预部署阵型战斗协议]预部署阵型战斗协议失败!! " + ret);
				_003C_003E4__this.PBOKNIEIKGH(stageId);
				break;
			}
		}

		public NHDHMHHJCGP()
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
	private sealed class HBNGOMOLIKH
	{
		public uint stageId;

		internal void JNMLHEEHBOG(object o)
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageId);
			if (dataById == null || dataById.NLCEOGLCJCH != 34)
			{
				if (Singleton<FBMILMFLJFI>.Instance.FLABHNDAHPG == OPAIOHOAACK.HallScene)
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false, KFAEDMADGKO: true);
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.GAIIMOCPJBH();
				}
			}
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(660u, true);
		}

		public HBNGOMOLIKH()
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
	private sealed class PKBIHKBDEDJ
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public AAHLAIHKOOP cmd;

		public PKBIHKBDEDJ()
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

		internal void AGNFPGLBJAH(int erCode)
		{
			_003C_003E4__this.PBOKNIEIKGH(cmd.BLLGIOPEADJ);
		}

		internal void FINPIICBCMG(int ret)
		{
			switch (ret)
			{
			case -1000002:
				if (_003C_003E4__this.EMBHIPDLEOB != null)
				{
					_003C_003E4__this.EMBHIPDLEOB.GCOIBHGFMOC();
					_003C_003E4__this.EMBHIPDLEOB = null;
				}
				_003C_003E4__this.EMBHIPDLEOB = new FADPNAGDAOF<AAHLAIHKOOP>(cmd);
				_003C_003E4__this.EMBHIPDLEOB.ECOIGLOGPHH(_003C_003E4__this.MNIGACNNNKH, (int erCode) =>
				{
					_003C_003E4__this.PBOKNIEIKGH(cmd.BLLGIOPEADJ);
				});
				Debug.LogError("[pvp战斗协议重新发送]开始战斗Start尝试重新发送协议!! " + ret);
				_003C_003E4__this.EMBHIPDLEOB.KBHDPBACCBG();
				break;
			case -1000001:
				_003C_003E4__this.MNIGACNNNKH(ret);
				break;
			default:
				Debug.LogError("[pvp战斗开始Start]开始战斗Start失败!! " + ret);
				_003C_003E4__this.PBOKNIEIKGH(cmd.BLLGIOPEADJ);
				break;
			}
		}
	}

	[CompilerGenerated]
	private sealed class PPHJEDJODOC
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public PEDJGMLDGJP cmd;

		public PPHJEDJODOC()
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

		internal void GADBNALNMBD(int errorCode)
		{
			AKIKKLEPDOJ CS_0024_003C_003E8__locals10 = new AKIKKLEPDOJ();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals10.errorCode = errorCode;
			if (CS_0024_003C_003E8__locals10.errorCode == -1000002)
			{
				if (_003C_003E4__this.AFIMBKBHBGN != null)
				{
					_003C_003E4__this.AFIMBKBHBGN.GCOIBHGFMOC();
				}
				_003C_003E4__this.AFIMBKBHBGN = new FADPNAGDAOF<PEDJGMLDGJP>(cmd);
				_003C_003E4__this.AFIMBKBHBGN.ECOIGLOGPHH(_003C_003E4__this.CFLBIDIADHP, (int erCode) =>
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.NEDEKMOEFOP(CS_0024_003C_003E8__locals10.errorCode);
				});
				Debug.LogError("[战斗协议重新发送]进入战斗IntoStage尝试重新发送协议!! " + CS_0024_003C_003E8__locals10.errorCode);
				_003C_003E4__this.AFIMBKBHBGN.KBHDPBACCBG();
			}
			else if (CS_0024_003C_003E8__locals10.errorCode == -1000001)
			{
				_003C_003E4__this.CFLBIDIADHP(CS_0024_003C_003E8__locals10.errorCode);
			}
			else
			{
				Debug.LogError("[战斗开始Into]进入开始战斗失败  !! " + CS_0024_003C_003E8__locals10.errorCode);
				_003C_003E4__this.NEDEKMOEFOP(CS_0024_003C_003E8__locals10.errorCode);
			}
		}
	}

	[CompilerGenerated]
	private sealed class AKIKKLEPDOJ
	{
		public int errorCode;

		public PPHJEDJODOC CS_0024_003C_003E8__locals1;

		public AKIKKLEPDOJ()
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

		internal void INPJEDLKLAG(int erCode)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.NEDEKMOEFOP(errorCode);
		}
	}

	[CompilerGenerated]
	private sealed class FMMMLPNNBGI
	{
		public MFLIDGNAOFD _003C_003E4__this;

		public FIIHFHDIGBF cmd;

		public FPMEMJGMAJF callback;

		internal void OCOFDCJEHIO(int erCode)
		{
			callback?.Invoke(erCode);
			if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
			{
				_003C_003E4__this.BKNMFHHNIBH();
			}
		}

		internal void KNHIFIFCMFB(int errorCode)
		{
			switch (errorCode)
			{
			case -1000002:
				if (_003C_003E4__this.JBLELGHMCMD != null)
				{
					_003C_003E4__this.JBLELGHMCMD.GCOIBHGFMOC();
					_003C_003E4__this.JBLELGHMCMD = null;
				}
				_003C_003E4__this.JBLELGHMCMD = new FADPNAGDAOF<FIIHFHDIGBF>(cmd);
				_003C_003E4__this.JBLELGHMCMD.ECOIGLOGPHH(callback, (int erCode) =>
				{
					callback?.Invoke(erCode);
					if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
					{
						_003C_003E4__this.BKNMFHHNIBH();
					}
				});
				_003C_003E4__this.JBLELGHMCMD.KBHDPBACCBG();
				Debug.LogError("[战斗结算]结算协议Result发送失败 开始重新发送协议");
				break;
			case -11212:
				Debug.LogError("[战斗结算]结算协议Result重复发送或者战斗尚未开始!! 退出到主场景");
				callback?.Invoke(errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					_003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			case -1000001:
				LoggerHelper.Info("[战斗结算]战斗结算Result协议成功");
				callback?.Invoke(errorCode);
				break;
			default:
				Debug.LogError("[战斗结算]战斗结算Result协议其他原因失败" + errorCode);
				callback?.Invoke(errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					_003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			}
		}

		public FMMMLPNNBGI()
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

	private KHNMHAAKMPA LFFEMLDNJBC;

	private HNOIJIAPLAD GCHIBKEILLK;

	private int MKCJLHIODBJ = -1;

	private bool JNFFIJOHGGG;

	private byte[] AIBPKJGDMMI;

	private byte[] PGBHHHDMBKK;

	private INNEPKDCCGK PEIMNEINELE;

	private GFCIPKGKJGL BDLHPCKJMGB;

	private AFGIKIOOAGF JJGDNAKLAIP;

	public const string KHCGHJEMDKN = "SandboxBuff";

	public const string HAPBAJFLGOI = "BattlePreResult";

	public const string CFFAAGKNAHD = "BattleExtraResult";

	private IPHBEHDEJNM EGHADHBGELB;

	private FPBJCEDENFE GIINFBCIDPF;

	private FADPNAGDAOF<FIIHFHDIGBF> JBLELGHMCMD;

	private Dictionary<IMMNCBAFDEG, FADPNAGDAOF<HPBNEGGLNAB>> NBHEPGALHGG;

	private FADPNAGDAOF<PEDJGMLDGJP> AFIMBKBHBGN;

	private FADPNAGDAOF<BENEMFHPKDM> BMGJABMAOCB;

	private FADPNAGDAOF<AAHLAIHKOOP> EMBHIPDLEOB;

	private FADPNAGDAOF<NEILFAJHOIO> HAMAMCLEOPK;

	private FADPNAGDAOF<NBABNBLDAOI> EJILLMHPBAN;

	public GFCIPKGKJGL PCCFJANHIDM => BDLHPCKJMGB;

	public AFGIKIOOAGF CBJLMLNMMDA => JJGDNAKLAIP;

	public void MNMBACBJABA(FIIHFHDIGBF FJIJPJEHALB, FPMEMJGMAJF JJKNCOLEFOO)
	{
		FMMMLPNNBGI CS_0024_003C_003E8__locals19 = new FMMMLPNNBGI();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.cmd = FJIJPJEHALB;
		CS_0024_003C_003E8__locals19.callback = JJKNCOLEFOO;
		LoggerHelper.Info("[战斗结算]开始发送战斗结算Result协议");
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals19.cmd, (int errorCode) =>
		{
			switch (errorCode)
			{
			case -1000002:
				if (CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD != null)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD.GCOIBHGFMOC();
					CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD = null;
				}
				CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD = new FADPNAGDAOF<FIIHFHDIGBF>(CS_0024_003C_003E8__locals19.cmd);
				CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD.ECOIGLOGPHH(CS_0024_003C_003E8__locals19.callback, (int erCode) =>
				{
					CS_0024_003C_003E8__locals19.callback?.Invoke(erCode);
					if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
					{
						CS_0024_003C_003E8__locals19._003C_003E4__this.BKNMFHHNIBH();
					}
				});
				CS_0024_003C_003E8__locals19._003C_003E4__this.JBLELGHMCMD.KBHDPBACCBG();
				Debug.LogError("[战斗结算]结算协议Result发送失败 开始重新发送协议");
				break;
			case -11212:
				Debug.LogError("[战斗结算]结算协议Result重复发送或者战斗尚未开始!! 退出到主场景");
				CS_0024_003C_003E8__locals19.callback?.Invoke(errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			case -1000001:
				LoggerHelper.Info("[战斗结算]战斗结算Result协议成功");
				CS_0024_003C_003E8__locals19.callback?.Invoke(errorCode);
				break;
			default:
				Debug.LogError("[战斗结算]战斗结算Result协议其他原因失败" + errorCode);
				CS_0024_003C_003E8__locals19.callback?.Invoke(errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			}
		});
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		NBHEPGALHGG = new Dictionary<IMMNCBAFDEG, FADPNAGDAOF<HPBNEGGLNAB>>();
		DNMBGNEOJPI();
	}

	private void CMJNNAPJAOB(PCOILLAMMGA FKPAKAAAKIA)
	{
		LoggerHelper.Info("[战斗结算]收到SC_StageResult");
		LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, CMJNNAPJAOB);
		Singleton<EEDEOLNDCFF>.Instance.DKCFIJDIGAH(FCNBKNFIMMH(FKPAKAAAKIA));
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(601u, FKPAKAAAKIA, LFFEMLDNJBC.JDJEJOHPFIP);
		dNJBEJGCEKM.HPBNKJPDKIC("FinishReason", (object)LFFEMLDNJBC.MLOOJILCKCA);
		dNJBEJGCEKM.HPBNKJPDKIC("BattlePreResult", (object)EGHADHBGELB);
		dNJBEJGCEKM.HPBNKJPDKIC("BattleExtraResult", (object)GIINFBCIDPF);
		Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
	}

	public void DCECKIMKMHJ(int AKLDKDNDKIP, AIFHJFOPFIN AIFHJFOPFIN)
	{
		PKBIHKBDEDJ CS_0024_003C_003E8__locals19 = new PKBIHKBDEDJ();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.cmd = new AAHLAIHKOOP();
		GFCIPKGKJGL gFCIPKGKJGL = Singleton<AccountNetCmdHandler>.Instance.JJFFBKHJBHF();
		CS_0024_003C_003E8__locals19.cmd.BLLGIOPEADJ = gFCIPKGKJGL?.MKFKIGOPDGB.StcStageId ?? 0;
		CS_0024_003C_003E8__locals19.cmd.NIHNJNIKMHE = AIFHJFOPFIN.PHOPOONHANL;
		CS_0024_003C_003E8__locals19.cmd.LJHKDMHGAMB = AIFHJFOPFIN.HMDCJDJBCCK;
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals19.cmd, (int ret) =>
		{
			switch (ret)
			{
			case -1000002:
				if (CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB != null)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB.GCOIBHGFMOC();
					CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB = null;
				}
				CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB = new FADPNAGDAOF<AAHLAIHKOOP>(CS_0024_003C_003E8__locals19.cmd);
				CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB.ECOIGLOGPHH(CS_0024_003C_003E8__locals19._003C_003E4__this.MNIGACNNNKH, (int erCode) =>
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals19.cmd.BLLGIOPEADJ);
				});
				Debug.LogError("[pvp战斗协议重新发送]开始战斗Start尝试重新发送协议!! " + ret);
				CS_0024_003C_003E8__locals19._003C_003E4__this.EMBHIPDLEOB.KBHDPBACCBG();
				break;
			case -1000001:
				CS_0024_003C_003E8__locals19._003C_003E4__this.MNIGACNNNKH(ret);
				break;
			default:
				Debug.LogError("[pvp战斗开始Start]开始战斗Start失败!! " + ret);
				CS_0024_003C_003E8__locals19._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals19.cmd.BLLGIOPEADJ);
				break;
			}
		});
		Singleton<AccountNetCmdHandler>.Instance.EJBFFGNNGKE();
	}

	public void GCOIBHGFMOC()
	{
		JELBJONPGEB();
		LFFEMLDNJBC.FJIJPJEHALB = null;
		JBLELGHMCMD?.GCOIBHGFMOC();
		JBLELGHMCMD = null;
		AFIMBKBHBGN?.GCOIBHGFMOC();
		AFIMBKBHBGN = null;
		BMGJABMAOCB?.GCOIBHGFMOC();
		BMGJABMAOCB = null;
		EMBHIPDLEOB?.GCOIBHGFMOC();
		EMBHIPDLEOB = null;
		HAMAMCLEOPK?.GCOIBHGFMOC();
		HAMAMCLEOPK = null;
		EJILLMHPBAN?.GCOIBHGFMOC();
		EJILLMHPBAN = null;
		if (NBHEPGALHGG != null)
		{
			foreach (KeyValuePair<IMMNCBAFDEG, FADPNAGDAOF<HPBNEGGLNAB>> item in NBHEPGALHGG)
			{
				item.Value?.GCOIBHGFMOC();
			}
		}
		NBHEPGALHGG = null;
		EGHADHBGELB = null;
		GIINFBCIDPF = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
	}

	public void MELBNLLEKPG(uint PAPNJOHELJJ, bool NNGNJHHMKAJ, bool KBEGIMBKPDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NHDHMHHJCGP CS_0024_003C_003E8__locals23 = new NHDHMHHJCGP();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals23.stageId = PAPNJOHELJJ;
		CS_0024_003C_003E8__locals23.cmd = new NBABNBLDAOI();
		CS_0024_003C_003E8__locals23.cmd.GICFPAGICGE = CS_0024_003C_003E8__locals23.stageId;
		CS_0024_003C_003E8__locals23.cmd.KOPEFMIMJMK = NNGNJHHMKAJ;
		if (KBEGIMBKPDA)
		{
			CS_0024_003C_003E8__locals23.cmd.LDOEJICGLLC = NBABNBLDAOI.GKMHPPIAPAM.FBHPJDBFAHP.NrtPvpDefend;
		}
		else
		{
			CS_0024_003C_003E8__locals23.cmd.LDOEJICGLLC = NBABNBLDAOI.GKMHPPIAPAM.FBHPJDBFAHP.NrtPvpAttack;
		}
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals23.cmd, (int ret) =>
		{
			switch (ret)
			{
			case -1000002:
				if (CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN != null)
				{
					CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN.GCOIBHGFMOC();
					CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN = null;
				}
				CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN = new FADPNAGDAOF<NBABNBLDAOI>(CS_0024_003C_003E8__locals23.cmd);
				CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN.ECOIGLOGPHH(CS_0024_003C_003E8__locals23.callback, (int erCode) =>
				{
					CS_0024_003C_003E8__locals23._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals23.stageId);
				});
				Debug.LogError("[预部署阵型战斗协议重新发送]预部署阵型尝试重新发送协议!! " + ret);
				CS_0024_003C_003E8__locals23._003C_003E4__this.EJILLMHPBAN.KBHDPBACCBG();
				break;
			case -1000001:
				CS_0024_003C_003E8__locals23.callback?.Invoke(ret);
				break;
			default:
				Debug.LogError("[预部署阵型战斗协议]预部署阵型战斗协议失败!! " + ret);
				CS_0024_003C_003E8__locals23._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals23.stageId);
				break;
			}
		});
	}

	private bool HJCEKCFPGHI()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
		{
			int num = oFFJEHPJNCP.KNJHDJNCIJH.PLIAKPIMEOB.PAPJDGEPNMB;
			if (num == 73)
			{
				if (oFFJEHPJNCP == null || oFFJEHPJNCP.KNJHDJNCIJH == null || oFFJEHPJNCP.KNJHDJNCIJH.BPGBGHNBPBI == null)
				{
					return false;
				}
				EINNGOPADBF endlessTower = oFFJEHPJNCP.KNJHDJNCIJH.BPGBGHNBPBI.EndlessTower;
				if (endlessTower == null)
				{
					return false;
				}
				OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(endlessTower.PHFCPKNENHD);
				if (dataById == null)
				{
					return false;
				}
				IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(endlessTower.KPHCPDGPJBC);
				if (dataById2 == null)
				{
					return false;
				}
				CNPODNALAPB dataById3 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(dataById2.CIJCPACCDMD.KBPCOLMMOPB());
				if (dataById3 == null)
				{
					return false;
				}
				return dataById.DLNMMODBIIJ >= dataById3.BKGLMCBIPHB;
			}
			return false;
		}
		return false;
	}

	public void BHCFOBHIGNJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LPODCIIGHID.PJJDODHEOAJ(new MMNHJKIJEJH(), JJKNCOLEFOO);
	}

	public void ECGAKGMMKLK(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL, List<uint> CKGCAOMHEGM = null, IReadOnlyList<BJKCBLHBPGJ> APLHFKABIOE = null, CLPLMGMNIEC AOOMDAPOHIG = null, bool JONNAIKEHOB = false, uint OPJNCKMPDJK = 0u, bool GLMJIOPOBEB = false, uint FHFDEJICAHD = 0u, IReadOnlyList<PHKICOOEBGF> FNEJMOPNEJE = null)
	{
		PPHJEDJODOC CS_0024_003C_003E8__locals39 = new PPHJEDJODOC();
		CS_0024_003C_003E8__locals39._003C_003E4__this = this;
		CS_0024_003C_003E8__locals39.cmd = new PEDJGMLDGJP();
		if (MJBCLIGOCKL != null)
		{
			foreach (PHKICOOEBGF item3 in MJBCLIGOCKL)
			{
				if (item3.FJLPDJOIEAI == 0L)
				{
					if (item3.IGCNNBMKLBP.FBHCKJCJMCL == FBHCKJCJMCL.None)
					{
						CS_0024_003C_003E8__locals39.cmd.NNLNCDFHMCM.Add(item3.ALHBKKJKIEO, (uint)item3.KOPEKKOAHAD);
						if (CKGCAOMHEGM == null || CKGCAOMHEGM.Count == 0)
						{
							CS_0024_003C_003E8__locals39.cmd.PDABLJBHNEP.Add((uint)item3.KOPEKKOAHAD);
						}
					}
					else
					{
						BKDKHKOMCJC bKDKHKOMCJC = new BKDKHKOMCJC();
						bKDKHKOMCJC.EEKPIJAHOFK = item3.FJLPDJOIEAI;
						bKDKHKOMCJC.OMPKIALFHKL = (uint)item3.KOPEKKOAHAD;
						bKDKHKOMCJC.FMGBEOFMIDM = item3.ALHBKKJKIEO;
						bKDKHKOMCJC.BOFNDDFNGMD = item3.JKBPCECFFCO;
						bKDKHKOMCJC.MKGNBELDDIP = PBHBFGFKBIA.Preset;
						bKDKHKOMCJC.NMNPJBJBFOC = item3.IGCNNBMKLBP.DFIKIPCKPHC;
						CS_0024_003C_003E8__locals39.cmd.PEBACIPDIIG = bKDKHKOMCJC;
					}
				}
				else
				{
					BKDKHKOMCJC bKDKHKOMCJC2 = new BKDKHKOMCJC();
					bKDKHKOMCJC2.EEKPIJAHOFK = item3.FJLPDJOIEAI;
					bKDKHKOMCJC2.OMPKIALFHKL = (uint)item3.KOPEKKOAHAD;
					bKDKHKOMCJC2.FMGBEOFMIDM = item3.ALHBKKJKIEO;
					bKDKHKOMCJC2.BOFNDDFNGMD = item3.JKBPCECFFCO;
					bKDKHKOMCJC2.MKGNBELDDIP = PBHBFGFKBIA.Friend;
					CS_0024_003C_003E8__locals39.cmd.PEBACIPDIIG = bKDKHKOMCJC2;
				}
				LoggerHelper.Info($"[暗区]  IntoStage   useGun.point_id  {item3.ALHBKKJKIEO}     useGun.gun_id   {item3.KOPEKKOAHAD}     ");
			}
			if (CKGCAOMHEGM != null && CKGCAOMHEGM.Count > 0)
			{
				for (int i = 0; i < CKGCAOMHEGM.Count; i++)
				{
					CS_0024_003C_003E8__locals39.cmd.PDABLJBHNEP.Add(CKGCAOMHEGM.get_Item(i));
				}
				CS_0024_003C_003E8__locals39.cmd.ONMJFIKBGHK = JONNAIKEHOB;
			}
			CS_0024_003C_003E8__locals39.cmd.MHJJDFIJHEK = OPJNCKMPDJK;
			if (AOOMDAPOHIG != null)
			{
				CS_0024_003C_003E8__locals39.cmd.BOFNDDFNGMD = (uint)AOOMDAPOHIG.JOIJGKFKFPE;
				JPFDABOIMFF jPFDABOIMFF = AOOMDAPOHIG.KFIMLLJOJML();
				CIDGKELKDDP cIDGKELKDDP = new CIDGKELKDDP();
				bool flag = false;
				if (AOOMDAPOHIG.JOIJGKFKFPE == 0)
				{
					for (int j = 0; j < jPFDABOIMFF.NDHMMAOAIGH.HKBCLHLLPBK(); j++)
					{
						JABKANNGELA jABKANNGELA = jPFDABOIMFF.NDHMMAOAIGH.POAEDOKBCBL(j);
						if (jABKANNGELA != null && jABKANNGELA.MKBACBHADCP && Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(jABKANNGELA.OMPKIALFHKL))
						{
							flag = true;
							ONBLJMJKPGA item = jABKANNGELA.LHBNJFDAGAL();
							cIDGKELKDDP.NNLNCDFHMCM.Add(item);
						}
					}
				}
				else
				{
					cIDGKELKDDP.MOLMKCBPIAH = jPFDABOIMFF.NDHMMAOAIGH.MELDKAGPOJJ();
					for (int k = 0; k < jPFDABOIMFF.NDHMMAOAIGH.HKBCLHLLPBK(); k++)
					{
						JABKANNGELA jABKANNGELA2 = jPFDABOIMFF.NDHMMAOAIGH.POAEDOKBCBL(k);
						if (jABKANNGELA2.MKBACBHADCP)
						{
							flag = true;
						}
						ONBLJMJKPGA item2 = jABKANNGELA2.LHBNJFDAGAL();
						cIDGKELKDDP.NNLNCDFHMCM.Add(item2);
					}
					if (AOOMDAPOHIG.PLMNOHIAGJH != null && AOOMDAPOHIG.PLMNOHIAGJH.LBPJFICJPJO == CAJHINBCBEJ.None)
					{
						if (jPFDABOIMFF.DPCKILMDLDD != null)
						{
							flag = flag || jPFDABOIMFF.DPCKILMDLDD.GKFKBKOLDIF != AOOMDAPOHIG.PLMNOHIAGJH.IMPMINEBNEM;
						}
						cIDGKELKDDP.JKMFNBBIMDC = (uint)AOOMDAPOHIG.PLMNOHIAGJH.IMPMINEBNEM;
					}
				}
				LoggerHelper.Info($"[预部署]  teamData teamIndex  {AOOMDAPOHIG.JOIJGKFKFPE}  Gun count {cIDGKELKDDP.NNLNCDFHMCM.Count}     ");
				CS_0024_003C_003E8__locals39.cmd.JHJIGLKDPPP = cIDGKELKDDP;
				CS_0024_003C_003E8__locals39.cmd.DFNEKHNGGOC = AOOMDAPOHIG.PHNMAENJAJD & flag;
				CS_0024_003C_003E8__locals39.cmd.PBOMHBPGCMH = AOOMDAPOHIG.PLMNOHIAGJH != null && AOOMDAPOHIG.PLMNOHIAGJH.LBPJFICJPJO != CAJHINBCBEJ.None;
				if (AOOMDAPOHIG.PLMNOHIAGJH != null && AOOMDAPOHIG.PLMNOHIAGJH.LBPJFICJPJO == CAJHINBCBEJ.None)
				{
					if (AOOMDAPOHIG.PLMNOHIAGJH.MKBACBHADCP())
					{
						CS_0024_003C_003E8__locals39.cmd.KEAOHKAEKPO = AOOMDAPOHIG.EMLMHKLDGCM;
						CS_0024_003C_003E8__locals39.cmd.NBKEMCLGJPH = AOOMDAPOHIG.PLMNOHIAGJH.FNIIHBAGMKJ.Clone();
					}
					CS_0024_003C_003E8__locals39.cmd.GKFKBKOLDIF = (uint)AOOMDAPOHIG.PLMNOHIAGJH.IMPMINEBNEM;
				}
				if (AOOMDAPOHIG.PLMNOHIAGJH != null && (AOOMDAPOHIG.PLMNOHIAGJH.LBPJFICJPJO == CAJHINBCBEJ.GuildWar || ((AOOMDAPOHIG.PLMNOHIAGJH.LBPJFICJPJO == CAJHINBCBEJ.Normal) & GLMJIOPOBEB)))
				{
					foreach (EIMCGCHFEJM item4 in AOOMDAPOHIG.PLMNOHIAGJH.FNIIHBAGMKJ.OABOLLJOILE)
					{
						if (item4.HMLOCELPAKD != 0)
						{
							CS_0024_003C_003E8__locals39.cmd.HMLOCELPAKD.Add(item4.HMLOCELPAKD);
						}
					}
				}
			}
			else if (FHFDEJICAHD != 0)
			{
				CS_0024_003C_003E8__locals39.cmd.PBOMHBPGCMH = true;
			}
		}
		if (APLHFKABIOE != null)
		{
			foreach (BJKCBLHBPGJ item5 in APLHFKABIOE)
			{
				CS_0024_003C_003E8__locals39.cmd.ADFFFMHNKHN.Add(item5.ALHBKKJKIEO, (uint)item5.OLBLDAPHLBF);
			}
		}
		if (FNEJMOPNEJE != null)
		{
			foreach (PHKICOOEBGF item6 in FNEJMOPNEJE)
			{
				CS_0024_003C_003E8__locals39.cmd.OPFBPBFDNGD.Add(item6.ALHBKKJKIEO, (uint)item6.KOPEKKOAHAD);
			}
		}
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals39.cmd, (int errorCode) =>
		{
			AKIKKLEPDOJ CS_0024_003C_003E8__locals42 = new AKIKKLEPDOJ();
			CS_0024_003C_003E8__locals42.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals39;
			CS_0024_003C_003E8__locals42.errorCode = errorCode;
			if (CS_0024_003C_003E8__locals42.errorCode == -1000002)
			{
				if (CS_0024_003C_003E8__locals39._003C_003E4__this.AFIMBKBHBGN != null)
				{
					CS_0024_003C_003E8__locals39._003C_003E4__this.AFIMBKBHBGN.GCOIBHGFMOC();
				}
				CS_0024_003C_003E8__locals39._003C_003E4__this.AFIMBKBHBGN = new FADPNAGDAOF<PEDJGMLDGJP>(CS_0024_003C_003E8__locals39.cmd);
				CS_0024_003C_003E8__locals39._003C_003E4__this.AFIMBKBHBGN.ECOIGLOGPHH(CS_0024_003C_003E8__locals39._003C_003E4__this.CFLBIDIADHP, (int erCode) =>
				{
					CS_0024_003C_003E8__locals42.CS_0024_003C_003E8__locals1._003C_003E4__this.NEDEKMOEFOP(CS_0024_003C_003E8__locals42.errorCode);
				});
				Debug.LogError("[战斗协议重新发送]进入战斗IntoStage尝试重新发送协议!! " + CS_0024_003C_003E8__locals42.errorCode);
				CS_0024_003C_003E8__locals39._003C_003E4__this.AFIMBKBHBGN.KBHDPBACCBG();
			}
			else if (CS_0024_003C_003E8__locals42.errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals39._003C_003E4__this.CFLBIDIADHP(CS_0024_003C_003E8__locals42.errorCode);
			}
			else
			{
				Debug.LogError("[战斗开始Into]进入开始战斗失败  !! " + CS_0024_003C_003E8__locals42.errorCode);
				CS_0024_003C_003E8__locals39._003C_003E4__this.NEDEKMOEFOP(CS_0024_003C_003E8__locals42.errorCode);
			}
		});
	}

	public void JELBJONPGEB()
	{
		LPODCIIGHID.GGBAEPMBPOH<AFGIKIOOAGF>(AFKDMDMGOAJ.MsgScStageStart, GJALBHAFDFB);
		LPODCIIGHID.GGBAEPMBPOH<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgScStageInto, OLBGLAABAHH);
		LPODCIIGHID.GGBAEPMBPOH<NBDHFMFLDOK>(AFKDMDMGOAJ.MsgScStageResultNext, DCGKIFHDANM);
		LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, CMJNNAPJAOB);
		LPODCIIGHID.GGBAEPMBPOH<CHJBFLGMIDF>(AFKDMDMGOAJ.MsgScSandBoxStageStartInfo, JKCPDPKGHKA);
		LPODCIIGHID.GGBAEPMBPOH<IPHBEHDEJNM>(AFKDMDMGOAJ.MsgScGuildBattlePreResult, PPCIDGACPGO);
	}

	private void PPCIDGACPGO(IPHBEHDEJNM KCJPFGFEOOM)
	{
		LoggerHelper.Info("[战斗结算]收到SC_GuildBattlePreResult");
		LPODCIIGHID.GGBAEPMBPOH<IPHBEHDEJNM>(AFKDMDMGOAJ.MsgScGuildBattlePreResult, PPCIDGACPGO);
		EGHADHBGELB = KCJPFGFEOOM;
	}

	public unsafe void LHJKNIMFKBL(HNOIJIAPLAD CECAKEFKCPJ, object[] BLBAOLKJKLI = null, uint BNFDLPKJGHE = 0u)
	{
		if (CECAKEFKCPJ.NLCEOGLCJCH == 24)
		{
			HOLDFJCGOMP hOLDFJCGOMP = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
			if (hOLDFJCGOMP != null)
			{
				CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
				uint gKEMCLDFLAF = hOLDFJCGOMP.MHFMOCFNFJN().PLDAKKNIMNB[hOLDFJCGOMP.PLIPDKCFPDD()];
				Singleton<FBMILMFLJFI>.Instance.ACFIKLPHPKE(gKEMCLDFLAF, CECAKEFKCPJ, cEGMFEDDFFH.OFCHBADIANN, cEGMFEDDFFH.AKNBEFCHJDP);
			}
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 25)
		{
			Singleton<FBMILMFLJFI>.Instance.NDIDHPIEHDH((uint)BLBAOLKJKLI[0], (uint)BLBAOLKJKLI[1], (uint)BLBAOLKJKLI[2], CECAKEFKCPJ.IHCHOJFOAAJ);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 11)
		{
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(CECAKEFKCPJ, (uint)BLBAOLKJKLI[0], GOLHHIBEAII: true);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 50)
		{
			Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (uint)BLBAOLKJKLI[1], (RepeatedField<uint>)BLBAOLKJKLI[2], KENDHBLOKBB: false, FGLMOKPIEGA: false, (int)BLBAOLKJKLI[3], (BLBAOLKJKLI.Length > 4) ? ((List<int>)BLBAOLKJKLI[4]) : null, (BLBAOLKJKLI.Length > 5) ? ((List<List<uint>>)BLBAOLKJKLI[5]) : null, (BLBAOLKJKLI.Length > 6) ? ((RepeatedField<uint>)BLBAOLKJKLI[6]) : null, (BLBAOLKJKLI.Length > 7) ? ((RepeatedField<uint>)BLBAOLKJKLI[7]) : null, (BLBAOLKJKLI.Length > 8) ? ((List<uint>)BLBAOLKJKLI[8]) : null);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 64)
		{
			Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (uint)BLBAOLKJKLI[1], (RepeatedField<uint>)BLBAOLKJKLI[2]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 34)
		{
			Singleton<FBMILMFLJFI>.Instance.NONNBCKBHCK(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (uint)BLBAOLKJKLI[1]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 51)
		{
			Singleton<FBMILMFLJFI>.Instance.ONCKNGPJIOG(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (uint)BLBAOLKJKLI[1], GOLHHIBEAII: true, (StageOther)BLBAOLKJKLI[2]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 53)
		{
			Singleton<FBMILMFLJFI>.Instance.DGDOAFKKHHD(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (StageOther)BLBAOLKJKLI[1], GOLHHIBEAII: true);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 54)
		{
			Singleton<FBMILMFLJFI>.Instance.DKONPHBLKKB(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (StageOther)BLBAOLKJKLI[1]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 43 || CECAKEFKCPJ.NLCEOGLCJCH == 44)
		{
			Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], GOLHHIBEAII: true, (StageOther)BLBAOLKJKLI[1]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 55)
		{
			Singleton<FBMILMFLJFI>.Instance.LCEPIDMNNDK(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (StageOther)BLBAOLKJKLI[1]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 57)
		{
			Singleton<FBMILMFLJFI>.Instance.JOCHKCCKGML(CECAKEFKCPJ, (OJKLJBHFLLF)BLBAOLKJKLI[0], (StageOther)BLBAOLKJKLI[1]);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 58 || CECAKEFKCPJ.NLCEOGLCJCH == 66)
		{
			Singleton<FBMILMFLJFI>.Instance.APNKHONCMLM(CECAKEFKCPJ, (StageOther)BLBAOLKJKLI[1], 0u, GOLHHIBEAII: true);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 70)
		{
			StageOther stageOther = (StageOther)BLBAOLKJKLI[1];
			if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(stageOther.WorldBoss.KPHCPDGPJBC))
			{
				KLIKAKFHHHP kLIKAKFHHHP = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(stageOther.WorldBoss.KPHCPDGPJBC);
				kLIKAKFHHHP.BGPPLNPPDNF(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI);
				stageOther.WorldBoss.PHFCPKNENHD = kLIKAKFHHHP.BILCKKLCHJO();
				uint num = kLIKAKFHHHP.KPNEGCKGCKA();
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(dataById, (OJKLJBHFLLF)BLBAOLKJKLI[0], (StageOther)BLBAOLKJKLI[1]);
				return;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(279007), HOMJKCMHFCE.OEFJKLGKDEC(320022), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 14)
		{
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(CECAKEFKCPJ, BNFDLPKJGHE, GOLHHIBEAII: false, (BLBAOLKJKLI.Length > 1) ? ((StageOther)BLBAOLKJKLI[1]) : null);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 71 || CECAKEFKCPJ.NLCEOGLCJCH == 72)
		{
			Singleton<FBMILMFLJFI>.Instance.EGGFLAJIGLM(CECAKEFKCPJ, null, GOLHHIBEAII: true, (BLBAOLKJKLI.Length > 1) ? ((StageOther)BLBAOLKJKLI[1]) : null);
		}
		else if (CECAKEFKCPJ.NLCEOGLCJCH == 73)
		{
			Singleton<FBMILMFLJFI>.Instance.PDFOFJLAOKE(CECAKEFKCPJ, null, GOLHHIBEAII: true, (BLBAOLKJKLI.Length > 1) ? ((StageOther)BLBAOLKJKLI[1]) : null);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(CECAKEFKCPJ, BNFDLPKJGHE);
		}
	}

	private void OLBGLAABAHH(GFCIPKGKJGL CBJNHMPKKCN)
	{
		BDLHPCKJMGB = CBJNHMPKKCN;
		PEIMNEINELE.LEADNIFHFPD.BLFPGCKKFLE(CBJNHMPKKCN.MKFKIGOPDGB, CBJNHMPKKCN.BPGBGHNBPBI);
		Singleton<MessageSystemEx>.Instance.SendMessage(101213u, CBJNHMPKKCN.MKFKIGOPDGB);
	}

	private void DMKOMEKOJHJ(GPEEKBGLJEC KCJPFGFEOOM)
	{
		LPODCIIGHID.GGBAEPMBPOH<GPEEKBGLJEC>(AFKDMDMGOAJ.MsgScWorldBossBattlePreResult, DMKOMEKOJHJ);
		FPEMCPHOEFN fPEMCPHOEFN = new FPEMCPHOEFN();
		fPEMCPHOEFN.JKOHLKGLPHP = new List<OBLKDALNBPJ>(KCJPFGFEOOM.NLDIEBOKMDP.Count);
		foreach (KeyValuePair<uint, uint> item in KCJPFGFEOOM.NLDIEBOKMDP)
		{
			OBLKDALNBPJ oBLKDALNBPJ = new OBLKDALNBPJ();
			oBLKDALNBPJ.HFECNFHCGGM = (int)item.Key;
			oBLKDALNBPJ.MBDABOECGJH = (int)item.Value;
			fPEMCPHOEFN.JKOHLKGLPHP.Add(oBLKDALNBPJ);
		}
		GIINFBCIDPF = fPEMCPHOEFN;
	}

	private bool BKNMFHHNIBH()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame))
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			return true;
		}
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		return true;
	}

	public void CIPPLHGGIMD(uint AKLDKDNDKIP, bool HAEDHHEFILE = false, StageOther FAGMGGJEEDO = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LAMOIOEIBMA CS_0024_003C_003E8__locals31 = new LAMOIOEIBMA();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals31.stage_id = AKLDKDNDKIP;
		FAGMGGJEEDO?.EndlessTower?.MBKDIPHKEFF.Clear();
		CS_0024_003C_003E8__locals31.cmd = new BENEMFHPKDM();
		CS_0024_003C_003E8__locals31.cmd.KOPEFMIMJMK = HAEDHHEFILE;
		CS_0024_003C_003E8__locals31.cmd.BLLGIOPEADJ = CS_0024_003C_003E8__locals31.stage_id;
		CS_0024_003C_003E8__locals31.cmd.BPGBGHNBPBI = FAGMGGJEEDO;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals31.stage_id, ignoreEmpty: true);
		if (dataById != null && Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, dataById) && DOIAAKIFOEE.OAALJNIPHJH((IPJEBGDPLAL)dataById.NLCEOGLCJCH))
		{
			CS_0024_003C_003E8__locals31.cmd.LJHKDMHGAMB = true;
		}
		CS_0024_003C_003E8__locals31.callback = (FPMEMJGMAJF)Delegate.Combine(CS_0024_003C_003E8__locals31.callback, (FPMEMJGMAJF)((int ret) =>
		{
			switch (ret)
			{
			case -1000002:
				if (CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB != null)
				{
					CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB.GCOIBHGFMOC();
					CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB = null;
				}
				CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB = new FADPNAGDAOF<BENEMFHPKDM>(CS_0024_003C_003E8__locals31.cmd);
				CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB.ECOIGLOGPHH(CS_0024_003C_003E8__locals31.callback, (int erCode) =>
				{
					CS_0024_003C_003E8__locals31._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals31.stage_id);
				});
				Debug.LogError("[战斗协议重新发送]开始战斗Start尝试重新发送协议!! " + ret);
				CS_0024_003C_003E8__locals31._003C_003E4__this.BMGJABMAOCB.KBHDPBACCBG();
				break;
			case -1000001:
				Singleton<MessageSystemEx>.Instance.SendMessage(301074u, CS_0024_003C_003E8__locals31.stage_id);
				break;
			default:
				Debug.LogError("[战斗开始Start]开始战斗Start失败!! " + ret);
				CS_0024_003C_003E8__locals31._003C_003E4__this.PBOKNIEIKGH(CS_0024_003C_003E8__locals31.stage_id);
				break;
			}
		}));
		CS_0024_003C_003E8__locals31.callback = (FPMEMJGMAJF)Delegate.Remove(CS_0024_003C_003E8__locals31.callback, new FPMEMJGMAJF(MNIGACNNNKH));
		CS_0024_003C_003E8__locals31.callback = (FPMEMJGMAJF)Delegate.Combine(CS_0024_003C_003E8__locals31.callback, new FPMEMJGMAJF(MNIGACNNNKH));
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals31.cmd, CS_0024_003C_003E8__locals31.callback);
		Singleton<AccountNetCmdHandler>.Instance.EJBFFGNNGKE();
	}

	private void DNMBGNEOJPI()
	{
		LPODCIIGHID.LAJFHCIHOJL<AFGIKIOOAGF>(AFKDMDMGOAJ.MsgScStageStart, GJALBHAFDFB);
		LPODCIIGHID.LAJFHCIHOJL<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgScStageInto, OLBGLAABAHH);
		LPODCIIGHID.LAJFHCIHOJL<NBDHFMFLDOK>(AFKDMDMGOAJ.MsgScStageResultNext, DCGKIFHDANM);
		LPODCIIGHID.LAJFHCIHOJL<CHJBFLGMIDF>(AFKDMDMGOAJ.MsgScSandBoxStageStartInfo, JKCPDPKGHKA);
	}

	private void DCGKIFHDANM(NBDHFMFLDOK PLDNADKNAIA)
	{
		IAMPNHJCJOO CS_0024_003C_003E8__locals19 = new IAMPNHJCJOO();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		byte[] array = null;
		switch (PLDNADKNAIA.NLCEOGLCJCH)
		{
		case IMMNCBAFDEG.BattleValid:
			array = AIBPKJGDMMI;
			break;
		case IMMNCBAFDEG.StageResult:
			array = PGBHHHDMBKK;
			break;
		}
		CS_0024_003C_003E8__locals19.resultNext = new HPBNEGGLNAB();
		CS_0024_003C_003E8__locals19.resultNext.LPPHEOJGKCO = PLDNADKNAIA.FDGPLIJIHOI;
		CS_0024_003C_003E8__locals19.resultNext.NLCEOGLCJCH = PLDNADKNAIA.NLCEOGLCJCH;
		if (array != null)
		{
			int num = (int)(CS_0024_003C_003E8__locals19.resultNext.LPPHEOJGKCO * 65500);
			int count = ((num + 65500 > array.Length) ? (array.Length - num) : 65500);
			CS_0024_003C_003E8__locals19.resultNext.MDOEPDEILIN = ByteString.CopyFrom(array, num, count);
		}
		LoggerHelper.Info($"[战斗结算]开始发送ResultNext  uploadTotal={array?.Length ?? 0}, chunkSize={((CS_0024_003C_003E8__locals19.resultNext.MDOEPDEILIN != null) ? CS_0024_003C_003E8__locals19.resultNext.MDOEPDEILIN.Length : 0)}");
		CS_0024_003C_003E8__locals19.resultType = PLDNADKNAIA.NLCEOGLCJCH;
		LPODCIIGHID.PJJDODHEOAJ(CS_0024_003C_003E8__locals19.resultNext, (int errorCode) =>
		{
			switch (errorCode)
			{
			case -1000002:
			{
				if (CS_0024_003C_003E8__locals19._003C_003E4__this.NBHEPGALHGG == null)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.NBHEPGALHGG = new Dictionary<IMMNCBAFDEG, FADPNAGDAOF<HPBNEGGLNAB>>();
				}
				CS_0024_003C_003E8__locals19._003C_003E4__this.NBHEPGALHGG.TryGetValue(CS_0024_003C_003E8__locals19.resultType, out var value);
				if (value != null)
				{
					value.GCOIBHGFMOC();
					value = null;
				}
				value = new FADPNAGDAOF<HPBNEGGLNAB>(CS_0024_003C_003E8__locals19.resultNext);
				value.ECOIGLOGPHH(null, (int erCode) =>
				{
					if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
					{
						CS_0024_003C_003E8__locals19._003C_003E4__this.BKNMFHHNIBH();
					}
				});
				value.KBHDPBACCBG();
				CS_0024_003C_003E8__locals19._003C_003E4__this.NBHEPGALHGG.set_Item(CS_0024_003C_003E8__locals19.resultType, value);
				Debug.LogError("[战斗结算]ResultNext结算协议发送失败 开始重新发送协议");
				break;
			}
			case -1000001:
				LoggerHelper.Info("[战斗结算]ResultNext战斗结算协议成功");
				break;
			default:
				Debug.LogError("[战斗结算]ResultNext战斗结算协议其他原因失败" + errorCode);
				if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.BKNMFHHNIBH();
				}
				break;
			}
		});
	}

	private void GJALBHAFDFB(AFGIKIOOAGF CLDMBLJJLNM)
	{
		JJGDNAKLAIP = CLDMBLJJLNM;
		PEIMNEINELE.LEADNIFHFPD.BFDANJGANNM(CLDMBLJJLNM.MKFKIGOPDGB, CLDMBLJJLNM.BPGBGHNBPBI);
		NKPCJIMOOLG.CKHGCCLDHFA("stageStart response! 进入战斗");
		Singleton<MessageSystemEx>.Instance.SendMessage(667u, CLDMBLJJLNM.MKFKIGOPDGB);
	}

	public void CFLBIDIADHP(int FBALCCPOKGO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(541u, FBALCCPOKGO);
	}

	public void BAHDLOMHKOF(uint DONIJOKCEHD, uint NAJIIMOICOE, uint GEBOGPMOFJH, uint AKLDKDNDKIP, bool NNGNJHHMKAJ = false)
	{
		StageOther stageOther = new StageOther();
		NGKCJKBBLLA nGKCJKBBLLA = new NGKCJKBBLLA();
		nGKCJKBBLLA.MLFAJAPNCIG = DONIJOKCEHD;
		nGKCJKBBLLA.CBLHHMLLKCE = NAJIIMOICOE;
		nGKCJKBBLLA.ILHHEBJIMJJ = GEBOGPMOFJH;
		stageOther.Mythic = nGKCJKBBLLA;
		CIPPLHGGIMD(AKLDKDNDKIP, NNGNJHHMKAJ, stageOther);
	}

	public unsafe void EGHACGOKGOJ(EDJAKPLCBOF HIEJNPHOLBP, StageSide GHCGIPIDMMI, uint JDJEJOHPFIP, bool CPLNJMDJLCO, JPKGADFIJAC MLOOJILCKCA, uint CFPDINLKEEA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			LKPKEOCIFAI.GCOIBHGFMOC();
			LKPKEOCIFAI.PIHOIOOGINC();
			LanguageDataManager.Instance.GCOIBHGFMOC();
			Singleton<ResUpdateSys>.Instance.LoadStaticTablePB(force: true);
			Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PLIAKPIMEOB, GOLHHIBEAII: true, Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JCKJOJMCEDB);
		}
		else
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.DMLAAAJAFLL.CBPPBBIJIFP<bool>("BattleReplay"))
			{
				return;
			}
			Singleton<AccountNetCmdHandler>.Instance.BEGBNNFHKOA();
			StageSide stageSide = PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB;
			DEOKFJNJEMK dEOKFJNJEMK = DEOKFJNJEMK.eStageWin;
			switch (HIEJNPHOLBP)
			{
			case EDJAKPLCBOF.StageWin:
				dEOKFJNJEMK = ((stageSide != GHCGIPIDMMI) ? DEOKFJNJEMK.eStageFailed : DEOKFJNJEMK.eStageWin);
				break;
			case EDJAKPLCBOF.StageFailed:
				dEOKFJNJEMK = ((MLOOJILCKCA == JPKGADFIJAC.RoundOver) ? DEOKFJNJEMK.eStageFailed : ((stageSide == GHCGIPIDMMI) ? DEOKFJNJEMK.eStageFailed : DEOKFJNJEMK.eStageWin));
				break;
			case EDJAKPLCBOF.StageOver:
				dEOKFJNJEMK = DEOKFJNJEMK.eStageOver;
				break;
			}
			FIIHFHDIGBF fIIHFHDIGBF = new FIIHFHDIGBF();
			switch (dEOKFJNJEMK)
			{
			case DEOKFJNJEMK.eStageWin:
				fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Win;
				break;
			case DEOKFJNJEMK.eStageFailed:
				fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Lose;
				break;
			case DEOKFJNJEMK.eStageOver:
				fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Over;
				break;
			}
			if (HJCEKCFPGHI())
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(597115L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
				{
					MMNHJKIJEJH dKMPBDOFJNA = new MMNHJKIJEJH();
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
					{
						//IL_0002: Invalid comparison between Unknown and I8
						if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*OpCode not supported: DebugBreak*/;
						if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = null;
						_ = 8;
						/*Error: End of method reached without returning.*/;
					});
				}, (dEOKFJNJEMK != DEOKFJNJEMK.eStageWin) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				return;
			}
			int bVBTVersion = ClientConfig.BVBTVersion;
			long[] values = new long[5]
			{
				DVI.CB,
				DVI.ST,
				DVI.CU,
				DVI.NP,
				bVBTVersion
			};
			fIIHFHDIGBF.ADGJMKEMMPB.AddRange(values);
			if (ClientConfig.BinaryVersion != null)
			{
				string arg = LKPKEOCIFAI.EAOEEGMBCKI(FFHMEDHDOCG.DDEILPGDLMM());
				fIIHFHDIGBF.GEGIKJJPDBA = $"{DVI.CB}.{ClientConfig.BinaryVersion.Binary}.{arg}";
			}
			else
			{
				fIIHFHDIGBF.GEGIKJJPDBA = "0.0.0";
			}
			fIIHFHDIGBF.FGAKNGFIEEP = GLFOJAEHJKG();
			COFKOADEIAK cOFKOADEIAK = (COFKOADEIAK)PEIMNEINELE.LEADNIFHFPD;
			cOFKOADEIAK.OFCHJEBIIKP();
			FIIHFHDIGBF.IEGBAAHLOBJ.NLJCECGCFCJ nLJCECGCFCJ = new FIIHFHDIGBF.IEGBAAHLOBJ.NLJCECGCFCJ();
			IDOKMKAAFBL iDOKMKAAFBL = cOFKOADEIAK.EMLACPILNKI().NKGFNBPBCGI<IDOKMKAAFBL>();
			nLJCECGCFCJ.PEINODAHNBE = iDOKMKAAFBL.NLLJGCGMMOE();
			nLJCECGCFCJ.PEINODAHNBE.RegretNum = (uint)CGEMHMDNGBH.ECFJNJHLJDG(0, Singleton<OGNDAJIEOHA>.Instance.CAOPDILONBK - Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK);
			nLJCECGCFCJ.PEINODAHNBE.FailedReason = ((nLJCECGCFCJ.PEINODAHNBE.FailedReason != LADHFFOBIHB.None) ? nLJCECGCFCJ.PEINODAHNBE.FailedReason : ((dEOKFJNJEMK == DEOKFJNJEMK.eStageFailed) ? LADHFFOBIHB.BattleFail : LADHFFOBIHB.None));
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
			{
				int num = oFFJEHPJNCP.KNJHDJNCIJH.PLIAKPIMEOB.PAPJDGEPNMB;
				if (oFFJEHPJNCP.KNJHDJNCIJH.JJPFELPADHE && EIDNMJOFNFF.PCBDPMJFDGN(oFFJEHPJNCP.KNJHDJNCIJH.PLIAKPIMEOB))
				{
					num = 0;
				}
				if (oFFJEHPJNCP.KNJHDJNCIJH is CEGMFEDDFFH cEGMFEDDFFH)
				{
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					Singleton<KILGDGPEMBF>.Instance.OJMLOIMIBDH(cEGMFEDDFFH.FOMNMGMFCOC);
				}
				if (num == 20)
				{
					uint num2 = (uint)Singleton<KCNFHMGJJHM>.Instance.KDMHBLFOMHC(oFFJEHPJNCP.JPAPDACHEFJ.IHCHOJFOAAJ);
					long num3 = Singleton<KCNFHMGJJHM>.Instance.IMKDMFJHMLA(oFFJEHPJNCP.JPAPDACHEFJ.IHCHOJFOAAJ);
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					fIIHFHDIGBF.AKKIOHAPEMJ = ((num2 >= num3) ? EGAHAJMOIEO.Win : EGAHAJMOIEO.Lose);
					JDJEJOHPFIP = 70020u;
				}
				if (num == 53)
				{
					IOPFGAFMMPO iOPFGAFMMPO = oFFJEHPJNCP.KNJHDJNCIJH as IOPFGAFMMPO;
					uint num4 = (uint)Singleton<KCNFHMGJJHM>.Instance.IDFIHDNEEKO(iOPFGAFMMPO.NNBEKCIJEKK);
					long num5 = Singleton<KCNFHMGJJHM>.Instance.CBKDIOFPHAA(iOPFGAFMMPO.NNBEKCIJEKK);
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					fIIHFHDIGBF.AKKIOHAPEMJ = ((num4 >= num5) ? EGAHAJMOIEO.Win : EGAHAJMOIEO.Lose);
					JDJEJOHPFIP = 70020u;
				}
				if (num == 51)
				{
					Singleton<KILGDGPEMBF>.Instance.FCAEGBHBLLM((int)oFFJEHPJNCP.JPAPDACHEFJ.IHCHOJFOAAJ);
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					if (MLOOJILCKCA == JPKGADFIJAC.UserSetFinish)
					{
						fIIHFHDIGBF.JIFHNBIEFDF = LBMCDLFGLAE.WinNotEnd;
					}
					else if (fIIHFHDIGBF.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
					{
						fIIHFHDIGBF.JIFHNBIEFDF = LBMCDLFGLAE.Win;
					}
					else
					{
						fIIHFHDIGBF.JIFHNBIEFDF = LBMCDLFGLAE.LoseWin;
					}
					fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Win;
				}
				if (num == 34)
				{
					List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(stageSide, list);
					for (int num6 = 0; num6 < list.Count; num6++)
					{
						HCMEGELGGDA hCMEGELGGDA = list.get_Item(num6);
						KKHIALHCCFB kKHIALHCCFB = new KKHIALHCCFB();
						kKHIALHCCFB.BJHIGAPDGBP = (uint)hCMEGELGGDA.MCGAGLHLLPG;
						kKHIALHCCFB.NBPPJHMEIBG = new InheritProperty();
						kKHIALHCCFB.NBPPJHMEIBG.Hp = hCMEGELGGDA.FNLEFMLEHNK;
						kKHIALHCCFB.NBPPJHMEIBG.WillValue = hCMEGELGGDA.BDILEKECPDO;
						kKHIALHCCFB.NBPPJHMEIBG.Potential = hCMEGELGGDA.KFEFKPKMNBF;
						nLJCECGCFCJ.PEINODAHNBE.MonopolyGunStatus.Add((uint)num6, kKHIALHCCFB);
					}
				}
				if (num == 43)
				{
					_ = oFFJEHPJNCP.KNJHDJNCIJH.BPGBGHNBPBI.Guild.MFLABPHCKND;
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					LPODCIIGHID.LAJFHCIHOJL<IPHBEHDEJNM>(AFKDMDMGOAJ.MsgScGuildBattlePreResult, PPCIDGACPGO);
				}
				if (num == 44)
				{
					_ = oFFJEHPJNCP.KNJHDJNCIJH.BPGBGHNBPBI.Guild.MFLABPHCKND;
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					LPODCIIGHID.LAJFHCIHOJL<IPHBEHDEJNM>(AFKDMDMGOAJ.MsgScGuildBattlePreResult, PPCIDGACPGO);
				}
				if (num == 60 || num == 72)
				{
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
				}
				if (num == 70)
				{
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
					LPODCIIGHID.LAJFHCIHOJL<GPEEKBGLJEC>(AFKDMDMGOAJ.MsgScWorldBossBattlePreResult, DMKOMEKOJHJ);
				}
				if (num == 72)
				{
					nLJCECGCFCJ.PEINODAHNBE.Points = CFPDINLKEEA;
				}
			}
			int iMBDBDFDNLH = 0;
			int num7 = 0;
			AIBPKJGDMMI = null;
			PGBHHHDMBKK = null;
			EGHADHBGELB = null;
			GIINFBCIDPF = null;
			CPLNJMDJLCO = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PLIAKPIMEOB.BIGDMKLOFBP && fIIHFHDIGBF.AKKIOHAPEMJ == EGAHAJMOIEO.Win;
			if (CPLNJMDJLCO)
			{
				lock (cOFKOADEIAK.AKKOFPMMLNN.PGHFDOKFGJO)
				{
					NBCRecorder nBCRecorder = cOFKOADEIAK.AKKOFPMMLNN.HDLLEENHECA;
					cOFKOADEIAK.AKKOFPMMLNN.BGEIFPKJBJP(nBCRecorder);
					LDJMAJOEPBM.AFJGCLCBDNO(nBCRecorder);
					AIBPKJGDMMI = nBCRecorder.ToByteArray();
					byte[] array;
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
						gZipStream.Write(AIBPKJGDMMI, 0, AIBPKJGDMMI.Length);
						gZipStream.Close();
						array = memoryStream.ToArray();
					}
					AIBPKJGDMMI = array;
					iMBDBDFDNLH = array.Length / 65500 + 1;
				}
			}
			PGBHHHDMBKK = nLJCECGCFCJ.ToByteArray();
			num7 = PGBHHHDMBKK.Length / 65500 + 1;
			fIIHFHDIGBF.PLOJGEPEHHL = (uint)iMBDBDFDNLH;
			fIIHFHDIGBF.CBGHMGNNAEG = (uint)num7;
			LPODCIIGHID.LAJFHCIHOJL<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, CMJNNAPJAOB);
			Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = true;
			LFFEMLDNJBC.MLOOJILCKCA = MLOOJILCKCA;
			LFFEMLDNJBC.FJIJPJEHALB = fIIHFHDIGBF;
			LFFEMLDNJBC.JDJEJOHPFIP = JDJEJOHPFIP;
			Singleton<MessageSystemEx>.Instance.SendMessage(717u, null);
			MNMBACBJABA(fIIHFHDIGBF, JJKNCOLEFOO);
			NKPCJIMOOLG.CKHGCCLDHFA($"结算上传数据:{fIIHFHDIGBF}");
		}
	}

	private unsafe void NEDEKMOEFOP(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -13150 || JENJHNLHGFO == -13001 || JENJHNLHGFO == -13708)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(103117), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}
		else if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
		{
			BKNMFHHNIBH();
		}
	}

	private void PBOKNIEIKGH(uint PAPNJOHELJJ)
	{
		HBNGOMOLIKH CS_0024_003C_003E8__locals2 = new HBNGOMOLIKH();
		CS_0024_003C_003E8__locals2.stageId = PAPNJOHELJJ;
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(304), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals2.stageId);
			if (dataById == null || dataById.NLCEOGLCJCH != 34)
			{
				if (Singleton<FBMILMFLJFI>.Instance.FLABHNDAHPG == OPAIOHOAACK.HallScene)
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false, KFAEDMADGKO: true);
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.GAIIMOCPJBH();
				}
			}
			DebugCenter.Instance.KPEIFOJEGOH();
			Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(660u, true);
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM ILNNHDBMNMF)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		if (LFFEMLDNJBC.FJIJPJEHALB != null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("结算上传数据失败！开始重新尝试");
			MNMBACBJABA(LFFEMLDNJBC.FJIJPJEHALB, null);
		}
	}

	public void MNIGACNNNKH(int FBALCCPOKGO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(600u, FBALCCPOKGO);
	}

	private static List<PGCEMCDNEJI> FCNBKNFIMMH(PCOILLAMMGA FKPAKAAAKIA)
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		list.AddRange(FKPAKAAAKIA.ICEAAHMCNGM);
		list.AddRange(FKPAKAAAKIA.EOMELKALGDE);
		list.AddRange(FKPAKAAAKIA.HECEPHGNKBN);
		if (FKPAKAAAKIA.BGOBEEDFHOL != null && FKPAKAAAKIA.BGOBEEDFHOL.OJAKCAPLHAF != null)
		{
			foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in FKPAKAAAKIA.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
			{
				list.AddRange(item.HKHNLAKKMGC);
			}
		}
		return list;
	}

	private void JKCPDPKGHKA(CHJBFLGMIDF PLDNADKNAIA)
	{
		if (PEIMNEINELE.LEADNIFHFPD is COFKOADEIAK cOFKOADEIAK)
		{
			cOFKOADEIAK.EEJDOMEICDN.CMNKIBFPOHL.AddRange(PLDNADKNAIA.DIKIAIPKKEG);
		}
	}

	private string GLFOJAEHJKG()
	{
		if (ClientConfig.ResVersion == null || ClientConfig.BinaryVersion == null)
		{
			return "0.0.0";
		}
		return $"{ClientConfig.ResVersion.Code}.{ClientConfig.BinaryVersion.Binary}.{ClientConfig.StcTableVersion}";
	}

	public IReadOnlyList<PHKICOOEBGF> MCIBMOFBCPM(HNOIJIAPLAD PLIAKPIMEOB)
	{
		List<PHKICOOEBGF> list = new List<PHKICOOEBGF>();
		if (PLIAKPIMEOB.OPHCNFHPCBI != null)
		{
			NAFDJLFBKBI[] pFOPKNPOBIA = PLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA;
			for (int i = 0; i < pFOPKNPOBIA.Length; i++)
			{
				NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
				if (nAFDJLFBKBI.KPJGNNOMFAE == 2)
				{
					int num = nAFDJLFBKBI.GLMHFKJLMDP;
					if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nAFDJLFBKBI.GLMHFKJLMDP) == null && nAFDJLFBKBI.BPCOPLDPNMF > 0)
					{
						num = nAFDJLFBKBI.BPCOPLDPNMF;
					}
					PHKICOOEBGF pHKICOOEBGF = new PHKICOOEBGF();
					pHKICOOEBGF.KOPEKKOAHAD = num;
					pHKICOOEBGF.ALHBKKJKIEO = (uint)nAFDJLFBKBI.ADGAEJOCILH;
					list.Add(pHKICOOEBGF);
				}
			}
		}
		return list;
	}
}

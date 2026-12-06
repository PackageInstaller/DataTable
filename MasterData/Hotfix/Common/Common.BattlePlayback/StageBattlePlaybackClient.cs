using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BattleVerify;
using Common.Debug;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using GF2.BattleRecorder;
using GF2.Data;
using GF2.FixedMath;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Newtonsoft.Json;
using ProtoCsmsg;
using ProtoObject;
using StaticTable;
using UnityEngine;

namespace Common.BattlePlayback;

[BEHBPPGFFJE]
public class StageBattlePlaybackClient
{
	public enum StageResult
	{
		eStageWin,
		eStageFailed,
		eStageOver
	}

	private class CustomLogHelper : ILogHelper
	{
		public StringBuilder StringBuilder { get; private set; } = new StringBuilder();

		public void Log(LogLevel level, object log)
		{
			string value = $"[{level}]{log}";
			StringBuilder.AppendLine(value);
			Console.WriteLine(value);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public StageBattlePlaybackClient _003C_003E4__this;

		public BattleReplayResult result;

		public CustomLogHelper logHelper;

		public EGALHIDCDMB directorEventHandler;

		public bool isException;

		public _003C_003Ec__DisplayClass13_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal void _003CRunForVerify_003Eb__1(Exception e)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"执行NBCOP出现异常，无法继续，e：{e}");
			isException = true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public StageBattlePlaybackClient _003C_003E4__this;

		public StageOther stageOther;

		public _003C_003Ec__DisplayClass20_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal void _003CStart_003Eb__0(IABCJINPGJE s)
		{
			s.BFDANJGANNM(_003C_003E4__this.m_StageStart, stageOther);
		}

		internal void _003CStart_003Eb__1(IABCJINPGJE s)
		{
			s.BLFPGCKKFLE(_003C_003E4__this.m_StageInto, stageOther);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public Semaphore semaphore;

		public _003C_003Ec__DisplayClass26_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private LAEBHMIKPNN m_BattleCore;

	private RepeatedField<NBCOP> m_NBCOPS;

	private StageBattle m_StageInto;

	private StageBattle m_StageStart;

	private NBCRecorder m_nbcRecorder;

	private int m_NextCommandIndex;

	private List<BattleRoundInfoForAI> _roundInfoForAIList;

	private BattleRoundInfoForAI _roundInfoForAI;

	public IABCJINPGJE BattleCore => m_BattleCore;

	public static void InitBattleVerify(string tablePath, string mapConfigPath, string serverName, Dictionary<uint, DarkZoneStcHeader> darkZoneMap, ILogHelper logger = null)
	{
		LPHFNACMGDH.OOJIKNBAODI(serverName);
		NKPCJIMOOLG.LCNLKAGEKPK(logger);
		LKPKEOCIFAI.LBMFBKMKOMM(tablePath);
		try
		{
			LanguageDataManager.Instance.IGACELKPMAH(DMKMMCGGAKC.CN);
			LanguageDataManager.Instance.GOKENNHLHMN(DMKMMCGGAKC.CN);
		}
		catch (Exception)
		{
		}
		FCFGBJGCAKC.DINPBADKNJN();
		JFPHANECBIP.DINPBADKNJN();
		LKPKEOCIFAI.GJCANLMIECC.ForcePreLoadAll();
		string[] files = Directory.GetFiles(mapConfigPath);
		foreach (string text in files)
		{
			if (!text.Contains(".meta"))
			{
				string[] array = ((!text.Contains("\\")) ? text.Split('/') : text.Split('\\'));
				try
				{
					int key = int.Parse(array[array.Length - 1].Split('.')[0]);
					MemoryStream memoryStream = new MemoryStream(File.ReadAllBytes(text));
					int num = 4;
					byte[] array2 = new byte[num];
					memoryStream.Read(array2, 0, num);
					int num2 = BitConverter.ToInt32(array2, 0);
					byte[] array3 = new byte[num2];
					memoryStream.Read(array3, 0, num2);
					DarkZoneStcHeader darkZoneStcHeader = new DarkZoneStcHeader();
					darkZoneStcHeader.MergeFrom(array3);
					darkZoneMap.Add((uint)key, darkZoneStcHeader);
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
					throw;
				}
			}
		}
	}

	public static bool GetVerifyBattleResult(DarkZoneStcHeader darkZoneMap, NBCRecorder recorder, StageBattle stageBattle, StageOther otherData, StageProgress stageProgress, SLGInfo slgInfoData, Valid valid)
	{
		bool verifyBattleResult = GetVerifyBattleResult(darkZoneMap, recorder, stageBattle, otherData, stageProgress, slgInfoData, valid, null, out var client);
		client?.Release();
		return verifyBattleResult;
	}

	public static BattleReplayResult GetBattleReplayResult(DarkZoneStcHeader darkZoneMap, NBCRecorder recorder, StageBattle stageBattle, StageOther otherData, StageProgress stageProgress, SLGInfo slgInfoData, Valid valid)
	{
		BattleReplayResult battleReplayResult = new BattleReplayResult();
		GetVerifyBattleResult(darkZoneMap, recorder, stageBattle, otherData, stageProgress, slgInfoData, valid, battleReplayResult, out var client);
		if (client != null && client._roundInfoForAIList != null)
		{
			string text = JsonConvert.SerializeObject(client._roundInfoForAIList);
			Console.WriteLine("AI数据：" + text);
			battleReplayResult.InfoForAI = text;
		}
		if (client?.BattleCore?.HDLLEENHECA != null)
		{
			NBCRecorder nBCRecorder = client.BattleCore.HDLLEENHECA;
			nBCRecorder.BVOPs.Clear();
			client.BattleCore.BGEIFPKJBJP(nBCRecorder);
			battleReplayResult.Data = nBCRecorder.Clone();
			LAEBHMIKPNN lAEBHMIKPNN = (LAEBHMIKPNN)client.BattleCore;
			List<KPMGCBPIFBH> list = new List<KPMGCBPIFBH>();
			foreach (JHIPCCLDIPC item2 in lAEBHMIKPNN.DIJNEGNMDGF)
			{
				item2.IDHPIPJFOED.AIKMOECHOBD(list);
				foreach (KPMGCBPIFBH item3 in list)
				{
					if (item3.NLCEOGLCJCH == FEEBKCEFLHH.ePlayer || item3.NLCEOGLCJCH == FEEBKCEFLHH.eEnemy || item3.NLCEOGLCJCH == FEEBKCEFLHH.eSummoned || item3.NLCEOGLCJCH == FEEBKCEFLHH.eBodyPart || item3.NLCEOGLCJCH == FEEBKCEFLHH.eMultiPartRole || item3.NLCEOGLCJCH == FEEBKCEFLHH.eMirage)
					{
						RoleShowInfo item = new RoleShowInfo
						{
							Uid = item3.GPNEDNDNELJ,
							Id = item3.LHDLJFHBFHA.BitId,
							Name = item3.MOLMKCBPIAH,
							StageSide = (int)item3.HPMLIOLJFFH
						};
						battleReplayResult.RoleSowInfo.Add(item);
					}
				}
			}
			client.Release();
			return battleReplayResult;
		}
		return null;
	}

	private void RunForVerify(BattleReplayResult result, CustomLogHelper logHelper)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals18 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.result = result;
		CS_0024_003C_003E8__locals18.logHelper = logHelper;
		CS_0024_003C_003E8__locals18.directorEventHandler = new EGALHIDCDMB();
		m_BattleCore.NICOOMJLNDH(CS_0024_003C_003E8__locals18.directorEventHandler);
		if (m_NBCOPS.Count <= 0)
		{
			WaitFinish();
			CollectResult(CS_0024_003C_003E8__locals18.result, CS_0024_003C_003E8__locals18.logHelper, CS_0024_003C_003E8__locals18.directorEventHandler);
			return;
		}
		CS_0024_003C_003E8__locals18.isException = false;
		m_NextCommandIndex = 0;
		m_BattleCore.KJIKBJOPADB((Exception e) =>
		{
			NKPCJIMOOLG.HCACLDKOOCC($"执行NBCOP出现异常，无法继续，e：{e}");
			CS_0024_003C_003E8__locals18.isException = true;
		});
		while (!CS_0024_003C_003E8__locals18.isException && TryEnqueueNextCommand(CS_0024_003C_003E8__locals18.result))
		{
			m_BattleCore.ECMONBGEHAG(OnGetResult);
		}
		void OnGetResult(FPKJNKJODNN battleCoreThread)
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.CollectResult(CS_0024_003C_003E8__locals18.result, CS_0024_003C_003E8__locals18.logHelper, CS_0024_003C_003E8__locals18.directorEventHandler);
			CS_0024_003C_003E8__locals18._003C_003E4__this.OnAfterCommandForAICollect(CS_0024_003C_003E8__locals18.result);
		}
	}

	private void CollectResult(BattleReplayResult result, CustomLogHelper logHelper, EGALHIDCDMB directorEventHandler)
	{
		m_BattleCore.HDLLEENHECA.BVOPs.Clear();
		m_BattleCore.BGEIFPKJBJP(m_BattleCore.HDLLEENHECA);
		int count = m_BattleCore.HDLLEENHECA.BVOPs.Count;
		string logs = logHelper.StringBuilder.ToString();
		EBCIIDAKHLK eBCIIDAKHLK = new EBCIIDAKHLK();
		foreach (JHIPCCLDIPC item in m_BattleCore.DIJNEGNMDGF)
		{
			eBCIIDAKHLK.FAOLLPJOFLH(item);
			item.IDHPIPJFOED.CFLDFEOLDLE(eBCIIDAKHLK);
		}
		byte[] bytes = eBCIIDAKHLK.EPCCEFBIFML.ToByteArray();
		List<COGIONIMADL> list = directorEventHandler.AFKHADINILB();
		BattleReplayNbcopResult battleReplayNbcopResult = new BattleReplayNbcopResult();
		battleReplayNbcopResult.BvopCount = count;
		battleReplayNbcopResult.Logs = logs;
		battleReplayNbcopResult.Snapshot = ByteString.CopyFrom(bytes);
		if (list != null && list.Count > 0)
		{
			battleReplayNbcopResult.Keyframes.AddRange(list);
		}
		result.NbcopResult.Add(battleReplayNbcopResult);
		logHelper.StringBuilder.Clear();
		directorEventHandler.HACKHKHIFHH();
	}

	private bool TryEnqueueNextCommand(BattleReplayResult result)
	{
		if (m_NextCommandIndex >= m_NBCOPS.Count)
		{
			return false;
		}
		NBCOP nBCOP = m_NBCOPS[m_NextCommandIndex];
		OnBeforeCommandForAICollect(result, nBCOP);
		m_BattleCore.NMMPIBKFIDE(nBCOP);
		m_NextCommandIndex++;
		return true;
	}

	private static bool GetVerifyBattleResult(DarkZoneStcHeader darkZoneMap, NBCRecorder recorder, StageBattle stageBattle, StageOther otherData, StageProgress stageProgress, SLGInfo slgInfoData, Valid valid, BattleReplayResult collectData, out StageBattlePlaybackClient client)
	{
		bool flag = false;
		StageBattle stageBattle2 = stageBattle.Clone();
		stageBattle2.Camps.Clear();
		foreach (FCLLMKKDFJD camp in stageBattle.Camps)
		{
			if (camp.ABJMHMEFHOE == DFPALOMGKIL.Player2)
			{
				stageBattle2.Camps.Add(camp);
			}
		}
		recorder.StageStart = stageBattle2;
		recorder.StageInto = stageBattle;
		recorder.Stage = null;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(recorder.StageInto.StcStageId);
		bool collectMsg = collectData != null;
		CustomLogHelper customLogHelper = null;
		if (collectData != null)
		{
			customLogHelper = new CustomLogHelper();
			NKPCJIMOOLG.LCNLKAGEKPK(customLogHelper);
		}
		Console.WriteLine($"StageType:{dataById.PAPJDGEPNMB}");
		client = null;
		switch ((IPJEBGDPLAL)dataById.PAPJDGEPNMB)
		{
		case IPJEBGDPLAL.DarkzoneStage:
		{
			MICJOAPKCJA mICJOAPKCJA = new MICJOAPKCJA();
			mICJOAPKCJA.FJLPDJOIEAI = slgInfoData.AttackUser.Uid;
			mICJOAPKCJA.HLPFBCFMBNI = slgInfoData;
			mICJOAPKCJA.MDLJCPCEJCM = (int)(slgInfoData.X - 1);
			mICJOAPKCJA.JNMGEKPDOCF = (int)(slgInfoData.Y - 1);
			ushort fABHKIENPEK = (ushort)CGEMHMDNGBH.ECFJNJHLJDG(0, OEOECJDKKGM.PNLPOAPCPPF(slgInfoData.Point));
			ushort lMBGELDDLDF = (ushort)CGEMHMDNGBH.ECFJNJHLJDG(0, OEOECJDKKGM.MGPCLHCKCHA(slgInfoData.Point));
			mICJOAPKCJA.GDNHGDBGDJN(OEOECJDKKGM.OOMJHFMKNCA(fABHKIENPEK, lMBGELDDLDF));
			int mapIndex = (int)slgInfoData.MapIndex;
			FCLLMKKDFJD fCLLMKKDFJD = null;
			for (int i = 0; i < stageBattle.Camps.Count; i++)
			{
				if (stageBattle.Camps[i].ABJMHMEFHOE == stageBattle.Side)
				{
					fCLLMKKDFJD = stageBattle.Camps[i];
					break;
				}
			}
			if (fCLLMKKDFJD != null)
			{
				RepeatedField<FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP> repeatedField = fCLLMKKDFJD.JMBPCDFFAIA;
				BGMLLHBLMKG[] array = new BGMLLHBLMKG[repeatedField.Count];
				for (int j = 0; j < repeatedField.Count; j++)
				{
					uint num2 = repeatedField[j].AFALBEJNOGK.JKOHLEAJKCF.BJHIGAPDGBP;
					array[j] = new BGMLLHBLMKG
					{
						BJHIGAPDGBP = num2,
						FNLEFMLEHNK = repeatedField[j].AFALBEJNOGK.OCCGECDCILC.OPPJLAANDMD[101]
					};
				}
				mICJOAPKCJA.BIPGMNKDJMN = array;
			}
			List<BPMGPDOJIBJ> list = new List<BPMGPDOJIBJ>();
			foreach (KeyValuePair<uint, ByteString> gridsDatum in darkZoneMap.GridsData)
			{
				byte[] data = gridsDatum.Value.ToByteArray();
				BPMGPDOJIBJ bPMGPDOJIBJ = new BPMGPDOJIBJ();
				bPMGPDOJIBJ.MergeFrom(data);
				list.Add(bPMGPDOJIBJ);
			}
			foreach (FHOACECHAHK item in list.get_Item(Math.Max(0, mapIndex - 1)).MDOEPDEILIN)
			{
				mICJOAPKCJA.PHCIBPKGEAC.Add(item.IHCHOJFOAAJ, item);
			}
			client = new StageBattlePlaybackClient(recorder, collectMsg, mICJOAPKCJA);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleResult(stageBattle);
		}
		case IPJEBGDPLAL.CashStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleScore(stageProgress, collectData);
		case IPJEBGDPLAL.WeeklyStage:
		{
			HNIHFNKKCHA weekly = otherData.Weekly;
			if (weekly.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB || weekly.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
			{
				client = new StageBattlePlaybackClient(recorder, collectMsg);
				client.Start(otherData);
				MLCGJJKBHBC mLCGJJKBHBC = new MLCGJJKBHBC();
				mLCGJJKBHBC.GHNDACEBIJM = weekly.BJHIGAPDGBP;
				if (weekly.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
				{
					mLCGJJKBHBC.ONLODFJOLDD = weekly.OOPCDMFNNIE;
				}
				client.BattleCore.EEJDOMEICDN.MDNOEKHCECD = mLCGJJKBHBC;
				EnqueueAllCommandForVerify(client, collectData, customLogHelper);
				return client.GetWeeklyScore(stageProgress, weekly.BJHIGAPDGBP, collectData);
			}
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleResult(stageBattle);
		}
		case IPJEBGDPLAL.MythicStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleResult(stageBattle);
		case IPJEBGDPLAL.StoryStage:
		case IPJEBGDPLAL.TryStage:
			return true;
		case IPJEBGDPLAL.EventScoreStage:
			_ = otherData.Score.FHIJJKLFAHG;
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			client.BattleCore.EEJDOMEICDN.AGNBDIOBOIB = otherData.Score.NDCNCJIHOED;
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetEventScoreStageScore(stageProgress, otherData.Score.NDCNCJIHOED, collectData);
		case IPJEBGDPLAL.InfiniteStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetCurrentInfinityBattleScore(stageProgress, collectData);
		case IPJEBGDPLAL.GuildOutpostStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			if (otherData != null && otherData.Guild != null)
			{
				client.BattleCore.EEJDOMEICDN.MOBOAONGKPB = otherData.Guild.MFLABPHCKND;
				client.BattleCore.EEJDOMEICDN.LKDMCCOBCAC = otherData.Guild.MFLABPHCKND;
			}
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.CheckGuildOutpostScore(stageProgress, otherData.Guild.MFLABPHCKND, collectData);
		case IPJEBGDPLAL.GuildBossStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			if (otherData != null && otherData.Guild != null)
			{
				client.BattleCore.EEJDOMEICDN.MOBOAONGKPB = otherData.Guild.MFLABPHCKND;
				client.BattleCore.EEJDOMEICDN.LKDMCCOBCAC = otherData.Guild.MFLABPHCKND;
			}
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.CheckGuildBossScore(stageProgress, otherData.Guild.MFLABPHCKND, collectData);
		case IPJEBGDPLAL.StakeScoreStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetStakeScore(stageProgress, collectData);
		case IPJEBGDPLAL.WorldBossStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetWorldBossScore(stageProgress, otherData.WorldBoss.KPHCPDGPJBC, collectData);
		case IPJEBGDPLAL.RougeStageV2:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleResult(stageBattle);
		case IPJEBGDPLAL.GuildwarBossrushStage:
		{
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			client.BattleCore.EEJDOMEICDN.NCGJHBNBBIP = otherData.GuildwarBossrush.EBMDNLECIFP;
			int num = 0;
			foreach (KeyValuePair<uint, IGONAOMGKDB.GCLEBMIDKGK.FIIGHOJLJII> item2 in otherData.GuildwarBossrush.PHMIPFILKJD)
			{
				if (item2.Key == 1)
				{
					num += Math.Max(0, (int)Math.Round(item2.Value.DPGBJOENADJ * 100f));
				}
			}
			client.BattleCore.EEJDOMEICDN.CKAPKBFAFDH = (uint)num;
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetGuildWarBossRushStageScore(stageProgress, collectData);
		}
		case IPJEBGDPLAL.EndlessTowerStage:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetEndlessTowerStageEnemyHpPercent(stageProgress, collectData);
		default:
			client = new StageBattlePlaybackClient(recorder, collectMsg);
			client.Start(otherData);
			EnqueueAllCommandForVerify(client, collectData, customLogHelper);
			return client.GetBattleResult(stageBattle);
		}
	}

	private static void EnqueueAllCommandForVerify(StageBattlePlaybackClient client, BattleReplayResult collectData, CustomLogHelper logHelper)
	{
		if (collectData == null)
		{
			client.EnqueueAllCommandForVerify();
			client.WaitFinish();
		}
		else
		{
			client.RunForVerify(collectData, logHelper);
		}
	}

	public bool AnysicResult(JMMDJNPBBBM battleFinish, NBCRecorder nbcRecorder, StageBattle stageBattle)
	{
		StageSide stageSide = BattleCore.PLPMIMIMGCB;
		StageResult stageResult = StageResult.eStageWin;
		switch ((EDJAKPLCBOF)battleFinish.ILFMDHCHEIA)
		{
		case EDJAKPLCBOF.StageWin:
			stageResult = ((stageSide != (StageSide)battleFinish.HPMLIOLJFFH) ? StageResult.eStageFailed : StageResult.eStageWin);
			break;
		case EDJAKPLCBOF.StageFailed:
			stageResult = ((stageSide == (StageSide)battleFinish.HPMLIOLJFFH) ? StageResult.eStageFailed : StageResult.eStageWin);
			break;
		case EDJAKPLCBOF.StageOver:
			stageResult = StageResult.eStageOver;
			break;
		}
		FIIHFHDIGBF fIIHFHDIGBF = new FIIHFHDIGBF();
		switch (stageResult)
		{
		case StageResult.eStageWin:
			fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Win;
			break;
		case StageResult.eStageFailed:
			fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Lose;
			break;
		case StageResult.eStageOver:
			fIIHFHDIGBF.AKKIOHAPEMJ = EGAHAJMOIEO.Over;
			break;
		}
		FIIHFHDIGBF.IEGBAAHLOBJ.NLJCECGCFCJ nLJCECGCFCJ = new FIIHFHDIGBF.IEGBAAHLOBJ.NLJCECGCFCJ();
		nLJCECGCFCJ.PEINODAHNBE = m_BattleCore.NLLJGCGMMOE();
		nLJCECGCFCJ.PEINODAHNBE.FailedReason = ((nLJCECGCFCJ.PEINODAHNBE.FailedReason != LADHFFOBIHB.None) ? nLJCECGCFCJ.PEINODAHNBE.FailedReason : ((stageResult == StageResult.eStageFailed) ? LADHFFOBIHB.BattleFail : LADHFFOBIHB.None));
		int iMBDBDFDNLH = 0;
		int iMBDBDFDNLH2 = 0;
		if (true)
		{
			iMBDBDFDNLH = nbcRecorder.ToByteArray().Length / 65500 + 1;
			iMBDBDFDNLH2 = nLJCECGCFCJ.ToByteArray().Length / 65500 + 1;
		}
		fIIHFHDIGBF.PLOJGEPEHHL = (uint)iMBDBDFDNLH;
		fIIHFHDIGBF.CBGHMGNNAEG = (uint)iMBDBDFDNLH2;
		Console.WriteLine($"当前阵营为: {BattleCore.PLPMIMIMGCB}  战斗结果为: {stageResult}  原因为:{battleFinish.MAAHNFPPCKM} StageSettleInfoId:{battleFinish.GLOIKPNOPKP}");
		if ((stageResult == StageResult.eStageWin && stageBattle.Result == EGAHAJMOIEO.Win) || (stageResult == StageResult.eStageFailed && stageBattle.Result == EGAHAJMOIEO.Lose) || (stageResult == StageResult.eStageOver && stageBattle.Result == EGAHAJMOIEO.Over))
		{
			return true;
		}
		return false;
	}

	public StageBattlePlaybackClient(NBCRecorder nbcRecorder, bool collectMsg, MICJOAPKCJA darkSlgInfoData = null)
	{
		m_nbcRecorder = nbcRecorder;
		m_StageInto = nbcRecorder.StageInto;
		m_StageStart = nbcRecorder.StageStart;
		m_NBCOPS = nbcRecorder.NBCOPs;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(m_StageInto.StcStageId);
		m_BattleCore = (LAEBHMIKPNN)BKAKIPGNLIN.CEKBLCKNGPI(dataById, NJDMBICFFEL: false, GCCCFEPMAFJ: false, MMGBJKIKIOI: false, HOJHAOPENNA: false, darkSlgInfoData);
		m_BattleCore.NPDMGKJOMDO(collectMsg);
		m_BattleCore.AAOGPAHNNHK(NFFBAGPNLOF.Verify);
		if (darkSlgInfoData == null)
		{
			return;
		}
		foreach (JHIPCCLDIPC item in m_BattleCore.DIJNEGNMDGF)
		{
			INNEPKDCCGK iNNEPKDCCGK = item.EMLACPILNKI();
			iNNEPKDCCGK.EEJDOMEICDN.GFCHIFCNDHF = 999;
			iNNEPKDCCGK.EEJDOMEICDN.GJPJLECLPHJ = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(item.JBKAGNAHCPG);
			item.IDHPIPJFOED.Init(iNNEPKDCCGK);
			item.BMEPLLHOOAJ.OOGPCDLIPMD(item.GPOKKJPMEGB.BONJLMMGMMJ);
		}
	}

	public void Start(StageOther stageOther)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.stageOther = stageOther;
		m_BattleCore.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.BFDANJGANNM(CS_0024_003C_003E8__locals6._003C_003E4__this.m_StageStart, CS_0024_003C_003E8__locals6.stageOther);
		});
		m_BattleCore.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.BLFPGCKKFLE(CS_0024_003C_003E8__locals6._003C_003E4__this.m_StageInto, CS_0024_003C_003E8__locals6.stageOther);
		});
		m_BattleCore.OIDGFPIENGH((IABCJINPGJE s) =>
		{
			s.Start();
		});
	}

	public void SetTestMode()
	{
		m_BattleCore.EEJDOMEICDN.OGCHGEFJNFI = true;
	}

	public void EnqueueAllCommand()
	{
		foreach (NBCOP nBCOP in m_NBCOPS)
		{
			m_BattleCore.NMMPIBKFIDE(nBCOP);
		}
		m_NextCommandIndex = m_NBCOPS.Count;
	}

	public void EnqueueAllCommandForVerify()
	{
		EnqueueAllCommand();
	}

	public void EnqueueNextCommand()
	{
		if (m_NextCommandIndex < m_NBCOPS.Count)
		{
			m_BattleCore.NMMPIBKFIDE(m_NBCOPS[m_NextCommandIndex]);
			m_NextCommandIndex++;
		}
	}

	public void WaitFinish()
	{
		WaitFinish(-1);
	}

	public bool WaitFinish(int timeoutMs)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals3.semaphore = new Semaphore(0, 1);
		m_BattleCore.ECMONBGEHAG(OnGetResult);
		return CS_0024_003C_003E8__locals3.semaphore.WaitOne(timeoutMs);
		void OnGetResult(FPKJNKJODNN battleCoreThread)
		{
			battleCoreThread.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals3.semaphore.Release();
		}
	}

	public bool GetBattleResult(StageBattle stageBattle)
	{
		JMMDJNPBBBM jMMDJNPBBBM = m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ;
		if (jMMDJNPBBBM != null)
		{
			return AnysicResult(jMMDJNPBBBM, m_nbcRecorder, stageBattle);
		}
		return false;
	}

	public bool GetWeeklyScore(StageProgress stageProgress, uint lineId, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = (uint)m_BattleCore.OAFGKAMJDGN.CLDJFIJHDJE.MGMJDBJOABG(lineId);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool GetEventScoreStageScore(StageProgress stageProgress, uint multiWaveId, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.IDFIHDNEEKO(multiWaveId);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool GetBattleScore(StageProgress stageProgress, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.CCAELAKNIAE(stageProgress.StageInfo.BLLGIOPEADJ);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool GetCurrentInfinityBattleScore(StageProgress stageProgress, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = (uint)m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.FCAEGBHBLLM(stageProgress.StageInfo.BLLGIOPEADJ);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool CheckGuildOutpostScore(StageProgress stageProgress, uint guildMissionId, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.CJDNCGKLABH(guildMissionId);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool CheckGuildBossScore(StageProgress stageProgress, uint guildMissionId, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.ABCEMAKCEMP(guildMissionId);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool GetStakeScore(StageProgress stageProgress, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.JPNGNAMJIPL(stageProgress.StageInfo.BLLGIOPEADJ);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	public bool GetWorldBossScore(StageProgress stageProgress, uint worldBossActId, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		long num = m_BattleCore.MJDAEMLDAOM.CLDJFIJHDJE.JNIEIKKOGHI(worldBossActId);
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	private bool GetGuildWarBossRushStageScore(StageProgress stageProgress, BattleReplayResult collectData)
	{
		JMMDJNPBBBM jMMDJNPBBBM = m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ;
		if (jMMDJNPBBBM == null)
		{
			return false;
		}
		long num = jMMDJNPBBBM.OOPCDMFNNIE;
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传分数:{stageProgress.Points}",
			Result = $"验证结果分数:{num}"
		});
		if (num != stageProgress.Points)
		{
			return false;
		}
		return true;
	}

	private bool GetEndlessTowerStageEnemyHpPercent(StageProgress stageProgress, BattleReplayResult collectData)
	{
		if (m_BattleCore.EEJDOMEICDN.AKKIOHAPEMJ == null)
		{
			return false;
		}
		StageProgress stageProgress2 = GetStageProgress();
		collectData?.OtherInfo.Add(new ReplayInfoPair
		{
			Source = $"战报上传所有怪物剩余血量百分比:{stageProgress.Points}",
			Result = $"验证结果所有怪物剩余血量百分比:{stageProgress2.EnemyHpPercent}"
		});
		if (stageProgress2.EnemyHpPercent != stageProgress.EnemyHpPercent)
		{
			return false;
		}
		return true;
	}

	public void SaveRecordData(string rootPath)
	{
		if (!Directory.Exists(rootPath))
		{
			Directory.CreateDirectory(rootPath);
		}
	}

	private StageProgress GetStageProgress()
	{
		return m_BattleCore.OAFGKAMJDGN.LLFPMFNNBDF.NLLJGCGMMOE();
	}

	public void Release()
	{
		m_BattleCore?.GCOIBHGFMOC();
		m_BattleCore = null;
	}

	private void OnBeforeCommandForAICollect(BattleReplayResult result, NBCOP nbcop)
	{
		if (result == null || nbcop == null)
		{
			return;
		}
		BMELDMHLCHM roleAction = nbcop.RoleAction;
		if (roleAction == null)
		{
			return;
		}
		List<NCNLJOAEJGK> result2 = new List<NCNLJOAEJGK>();
		_roundInfoForAI = new BattleRoundInfoForAI();
		_roundInfoForAI.RoleId = roleAction.GGCNAAFDMME;
		_roundInfoForAI.Round = roleAction.CNLDLBNDOJO;
		long fDJILAAJAHE = roleAction.GGCNAAFDMME;
		KPMGCBPIFBH kPMGCBPIFBH = (KPMGCBPIFBH)m_BattleCore.OAFGKAMJDGN.IDHPIPJFOED.DGAMOHFHBEJ(fDJILAAJAHE);
		_roundInfoForAI.RoleStcId = kPMGCBPIFBH.MCGAGLHLLPG;
		_roundInfoForAI.RoleGrid = kPMGCBPIFBH.BHHDFGNPJGE.ToString();
		_roundInfoForAI.CanMoveGridCount = kPMGCBPIFBH.JMJGDAGECHD(DevelopProperty.Ap);
		LNPADGHKLEF.IABDKMCFIMO(kPMGCBPIFBH, result2);
		_roundInfoForAI.MoveGridList = new List<string>();
		foreach (NCNLJOAEJGK item3 in result2)
		{
			_roundInfoForAI.MoveGridList.Add(item3.ToString());
		}
		List<KPMGCBPIFBH> list = new List<KPMGCBPIFBH>();
		m_BattleCore.OAFGKAMJDGN.IDHPIPJFOED.JHILCHBJGKA(kPMGCBPIFBH.HPMLIOLJFFH, list);
		_roundInfoForAI.EnemyCount = list.Count;
		_roundInfoForAI.EnemyList = new List<GPFKECAHLGJ>();
		foreach (KPMGCBPIFBH item4 in list)
		{
			GPFKECAHLGJ item = new GPFKECAHLGJ
			{
				BHHDFGNPJGE = item4.BHHDFGNPJGE.ToString(),
				OPPJLAANDMD = new Dictionary<DevelopProperty, long>
				{
					{
						DevelopProperty.Hp,
						item4.JMJGDAGECHD(DevelopProperty.Hp)
					},
					{
						DevelopProperty.ShieldHp,
						item4.JMJGDAGECHD(DevelopProperty.ShieldHp)
					}
				}
			};
			_roundInfoForAI.EnemyList.Add(item);
		}
		Dictionary<long, int> dictionary = null;
		if (kPMGCBPIFBH.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			IReadOnlyDictionary<JBIKOJNGKIP, CGDNCFOLPIG> readOnlyDictionary = AAKDAINNPBB.BHJBCLPFCCK;
			if (readOnlyDictionary != null)
			{
				dictionary = new Dictionary<long, int>();
				JHIPCCLDIPC jHIPCCLDIPC = kPMGCBPIFBH.EDAKGPGPHHA;
				_ = jHIPCCLDIPC.BMEPLLHOOAJ;
				_ = jHIPCCLDIPC.GPOKKJPMEGB.BONJLMMGMMJ;
				Vector3 gKJIFONJBBI = kPMGCBPIFBH.NLNIOFKGBOH;
				uint occupySize = kPMGCBPIFBH.AENAHKGIEBP;
				float iMBDBDFDNLH = GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, gKJIFONJBBI);
				_roundInfoForAI.SkillList = new List<GFKPHDHPBBM>();
				foreach (KeyValuePair<JBIKOJNGKIP, CGDNCFOLPIG> item5 in readOnlyDictionary)
				{
					dictionary.set_Item((long)item5.Value.IMMLAELBCLA, (int)item5.Key);
					GFKPHDHPBBM gFKPHDHPBBM = new GFKPHDHPBBM
					{
						BOEJKPDMCBH = item5.Value.IMMLAELBCLA,
						JBIKOJNGKIP = (int)item5.Key,
						ECEIJDOKKNF = item5.Value.ECEIJDOKKNF(),
						GJONFKHDAMJ = (int)item5.Value.GJONFKHDAMJ.DNKINNAGKKE,
						KAHBMAHOACK = (HLPFMODOINK)item5.Value.OHJJNCNJCCN.IGPFKLFJLLB,
						CLBEPHNHPGJ = new List<string>()
					};
					result2.Clear();
					BattleBtUtils.GetGridsInSkillRangeAndInBound(jHIPCCLDIPC, item5.Value, kPMGCBPIFBH.BHHDFGNPJGE, fix64.MEKONCAOKFG(iMBDBDFDNLH), ref result2, (int)occupySize);
					foreach (NCNLJOAEJGK item6 in result2)
					{
						gFKPHDHPBBM.CLBEPHNHPGJ.Add(item6.ToString());
					}
					_roundInfoForAI.SkillList.Add(gFKPHDHPBBM);
				}
			}
		}
		m_BattleCore.OAFGKAMJDGN.IDHPIPJFOED.HOHPDMHDIDC(kPMGCBPIFBH.HPMLIOLJFFH, list);
		_roundInfoForAI.FriendList = new List<PAMENGFELGO>();
		foreach (KPMGCBPIFBH item7 in list)
		{
			PAMENGFELGO item2 = new PAMENGFELGO
			{
				BHHDFGNPJGE = item7.BHHDFGNPJGE.ToString(),
				OPPJLAANDMD = new Dictionary<DevelopProperty, long>
				{
					{
						DevelopProperty.Hp,
						item7.JMJGDAGECHD(DevelopProperty.Hp)
					},
					{
						DevelopProperty.ShieldHp,
						item7.JMJGDAGECHD(DevelopProperty.ShieldHp)
					}
				}
			};
			_roundInfoForAI.FriendList.Add(item2);
		}
		_roundInfoForAI.CoverGridList = new List<string>();
		NLFNBAOCONH nLFNBAOCONH = kPMGCBPIFBH.EDAKGPGPHHA.BMEPLLHOOAJ;
		IReadOnlyDictionary<long, BJCONBOLNOE> readOnlyDictionary2 = m_BattleCore.OAFGKAMJDGN.GPOKKJPMEGB.DFFNGPPLIJC;
		if (readOnlyDictionary2 != null)
		{
			foreach (KeyValuePair<long, BJCONBOLNOE> item8 in readOnlyDictionary2)
			{
				BJCONBOLNOE value = item8.Value;
				if (value.BFNMHCFDELN != BOKGBPANEEH.Destruction && (value.MIEDEBMLGDC == PPDNHDBFLLD.CenterCover || value.MIEDEBMLGDC == PPDNHDBFLLD.FourCross))
				{
					uint bMIIGAFHLBN = value.LLKEKCFKIME[0].BMIIGAFHLBN;
					NCNLJOAEJGK nCNLJOAEJGK = nLFNBAOCONH.EFNOKNLJFLE(bMIIGAFHLBN);
					_roundInfoForAI.CoverGridList.Add(nCNLJOAEJGK.ToString());
				}
			}
		}
		foreach (BMELDMHLCHM item9 in roleAction.PGKHFAIIAJA.PGKHFAIIAJA)
		{
			switch (item9.OCBKOKIHDOB)
			{
			case BMELDMHLCHM.FOIBMIIGEID.Skill:
			{
				CLJGDBPFNEI cLJGDBPFNEI = item9.AMOOGBFOCCJ;
				_roundInfoForAI.CastSkillId = cLJGDBPFNEI.GPAOPDMHHFH;
				int value2 = -1;
				dictionary?.TryGetValue(cLJGDBPFNEI.GPAOPDMHHFH, out value2);
				_roundInfoForAI.CastSkillType = value2;
				uint iHCHOJFOAAJ = cLJGDBPFNEI.MJIAKNONJHC;
				NCNLJOAEJGK nCNLJOAEJGK2 = nLFNBAOCONH.EFNOKNLJFLE(iHCHOJFOAAJ);
				_roundInfoForAI.CastSkillGrid = nCNLJOAEJGK2.ToString();
				uint iHCHOJFOAAJ2 = cLJGDBPFNEI.MCLOGDOBJIH;
				NCNLJOAEJGK nCNLJOAEJGK3 = nLFNBAOCONH.EFNOKNLJFLE(iHCHOJFOAAJ2);
				_roundInfoForAI.SkillTargetGrid = nCNLJOAEJGK3.ToString();
				break;
			}
			}
		}
	}

	private void OnAfterCommandForAICollect(BattleReplayResult result)
	{
		if (result != null && _roundInfoForAI != null)
		{
			long roleId = _roundInfoForAI.RoleId;
			NCNLJOAEJGK nCNLJOAEJGK = ((KPMGCBPIFBH)m_BattleCore.OAFGKAMJDGN.IDHPIPJFOED.DGAMOHFHBEJ(roleId)).BHHDFGNPJGE;
			_roundInfoForAI.EndRoleGrid = nCNLJOAEJGK.ToString();
			if (_roundInfoForAIList == null)
			{
				_roundInfoForAIList = new List<BattleRoundInfoForAI>();
			}
			_roundInfoForAIList.Add(_roundInfoForAI);
			_roundInfoForAI = null;
		}
	}
}

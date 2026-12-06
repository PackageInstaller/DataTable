using System;
using System.IO;
using System.Text;
using GF2.Battle;
using GF2.Battle.Replay;
using GF2.BattleRecorder;
using Google.Protobuf;
using LogEngine;

public class BHKIHAEFDDF : FMNJPLNCJFE, IDisposable
{
	private readonly BinaryReader FBFMLGKHLME;

	private Stream AIFJPCEOEND => FBFMLGKHLME.BaseStream;

	private NBCOP OFADGCPLCBF()
	{
		NBCOP nBCOP = new NBCOP();
		int count = FBFMLGKHLME.ReadInt32();
		byte[] data = FBFMLGKHLME.ReadBytes(count);
		nBCOP.MergeFrom(data);
		return nBCOP;
	}

	private (EGBMAKFBMOC, PJLAPJPIJFN) DLHPBPBPGHL()
	{
		EGBMAKFBMOC eGBMAKFBMOC = new EGBMAKFBMOC();
		PJLAPJPIJFN item = (PJLAPJPIJFN)FBFMLGKHLME.ReadInt32();
		long mGCHOMNCHKJ = FBFMLGKHLME.ReadInt64();
		int hOLGLJJKALN = FBFMLGKHLME.ReadInt32();
		uint oGMMFJMFBMM = FBFMLGKHLME.ReadUInt32();
		int num = FBFMLGKHLME.ReadInt32();
		byte[] eJAPKFKLGAL = FBFMLGKHLME.ReadBytes(num);
		eGBMAKFBMOC.PKBKGFGNFBL(mGCHOMNCHKJ, hOLGLJJKALN, oGMMFJMFBMM, eJAPKFKLGAL, num);
		return (eGBMAKFBMOC, item);
	}

	private BHKIHAEFDDF(Stream PIDKCNDGKEF, Encoding CEDLMKNDODE)
	{
		FBFMLGKHLME = new BinaryReader(PIDKCNDGKEF, CEDLMKNDODE);
	}

	public BHKIHAEFDDF(Stream PIDKCNDGKEF)
		: this(PIDKCNDGKEF, Encoding.UTF8)
	{
	}

	public void Dispose()
	{
		FBFMLGKHLME.Dispose();
	}

	private ReplayEnvironment IPJOCFKHIGK(int IBACLLMPNJJ)
	{
		if (IBACLLMPNJJ >= 1)
		{
			return new ReplayEnvironment
			{
				BranchName = FBFMLGKHLME.ReadString(),
				CU = FBFMLGKHLME.ReadInt64(),
				NP = FBFMLGKHLME.ReadInt64(),
				ST = FBFMLGKHLME.ReadInt64(),
				CB = FBFMLGKHLME.ReadInt64()
			};
		}
		return default;
	}

	private bool DECCPKCAALM()
	{
		return AIFJPCEOEND.Position == AIFJPCEOEND.Length;
	}

	public ReplayFile HIPMECGJPNO()
	{
		ReplayFile replayFile = ReplayFile.LFEJBIAGOFG();
		int num = FBFMLGKHLME.ReadInt32();
		if (num != 1 && num != 2 && num != 3 && num != 4)
		{
			return replayFile;
		}
		replayFile.Uid = FBFMLGKHLME.ReadString();
		replayFile.StageId = FBFMLGKHLME.ReadInt64();
		replayFile.CreationTime = FBFMLGKHLME.ReadInt64();
		replayFile.Environment = IPJOCFKHIGK(num);
		if (num >= 2)
		{
			replayFile.IsTest = FBFMLGKHLME.ReadBoolean();
		}
		if (num >= 3)
		{
			replayFile.SnapshotSchemaHash = FBFMLGKHLME.ReadInt64();
		}
		if (num >= 4)
		{
			replayFile.IsReplay = FBFMLGKHLME.ReadBoolean();
		}
		while (!DECCPKCAALM())
		{
			switch (FBFMLGKHLME.ReadInt32())
			{
			case 2:
			{
				NBCOP value = OFADGCPLCBF();
				NbcopRecord item4 = new NbcopRecord
				{
					Value = value
				};
				replayFile.RecordList.Add(item4);
				break;
			}
			case 3:
			{
				(EGBMAKFBMOC, PJLAPJPIJFN) tuple = DLHPBPBPGHL();
				EGBMAKFBMOC item = tuple.Item1;
				PJLAPJPIJFN item2 = tuple.Item2;
				SnapshotItemRecord item3 = new SnapshotItemRecord
				{
					Value = item,
					SnapshotTiming = item2
				};
				replayFile.RecordList.Add(item3);
				break;
			}
			default:
				LoggerHelper.Error("回放文件已损坏! " + replayFile.ToString());
				replayFile.IsCorrupted = true;
				return replayFile;
			}
		}
		return replayFile;
	}
}

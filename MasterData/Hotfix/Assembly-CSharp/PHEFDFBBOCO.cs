using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GF2.Audio.Debugger;

internal sealed class PHEFDFBBOCO
{
	private sealed class DNDGKDLDIPA
	{
		internal AudioProfilerEvent EGEJNCMLFMN;

		internal double IMBDBDFDNLH;

		public DNDGKDLDIPA()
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
	private sealed class EOCGNFEPEKM
	{
		public long now;

		public PHEFDFBBOCO _003C_003E4__this;

		internal bool EPOEKMGHAAH(AudioProfilerEvent item)
		{
			long num = item.parameterBatch.firstUs + 1000000;
			if (num <= now)
			{
				return true;
			}
			_003C_003E4__this.AOBAIAMEHOD = Math.Min(_003C_003E4__this.AOBAIAMEHOD, num);
			return false;
		}

		public EOCGNFEPEKM()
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
	private sealed class PLDKNOIAPJM
	{
		public AudioProfilerEvent boundary;

		public PLDKNOIAPJM()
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

		internal bool IDBJIHIBJNC(AudioProfilerEvent item)
		{
			if ((boundary.sourceId == 0L || item.sourceId != boundary.sourceId) && (boundary.playerId == 0L || item.playerId != boundary.playerId) && (boundary.actorId == 0L || item.actorId != boundary.actorId) && (boundary.ownerId == 0L || item.ownerId != boundary.ownerId))
			{
				if (boundary.contextId != 0L)
				{
					return item.contextId == boundary.contextId;
				}
				return false;
			}
			return true;
		}
	}

	private const int OIONPMGFGGK = 128;

	private readonly Dictionary<(string stage, long source, string control, bool numeric), DNDGKDLDIPA> GDOHPHAFIEO = new Dictionary<(string, long, string, bool), DNDGKDLDIPA>();

	private readonly Action<AudioProfilerEvent> FNHHDHCCKBA;

	private long AOBAIAMEHOD = long.MaxValue;

	internal void BNEFKGKMONE(AudioProfilerEvent PMMLMFADNNA)
	{
		PLDKNOIAPJM CS_0024_003C_003E8__locals11 = new PLDKNOIAPJM();
		CS_0024_003C_003E8__locals11.boundary = PMMLMFADNNA;
		if (GDOHPHAFIEO.Count != 0)
		{
			NEAOGBMEMGI((AudioProfilerEvent item) => (CS_0024_003C_003E8__locals11.boundary.sourceId != 0L && item.sourceId == CS_0024_003C_003E8__locals11.boundary.sourceId) || (CS_0024_003C_003E8__locals11.boundary.playerId != 0L && item.playerId == CS_0024_003C_003E8__locals11.boundary.playerId) || (CS_0024_003C_003E8__locals11.boundary.actorId != 0L && item.actorId == CS_0024_003C_003E8__locals11.boundary.actorId) || (CS_0024_003C_003E8__locals11.boundary.ownerId != 0L && item.ownerId == CS_0024_003C_003E8__locals11.boundary.ownerId) || (CS_0024_003C_003E8__locals11.boundary.contextId != 0L && item.contextId == CS_0024_003C_003E8__locals11.boundary.contextId));
		}
	}

	private void NEAOGBMEMGI(Predicate<AudioProfilerEvent> ECHJIGODBLP)
	{
		List<((string, long, string, bool), DNDGKDLDIPA)> list = new List<((string, long, string, bool), DNDGKDLDIPA)>();
		foreach (KeyValuePair<(string, long, string, bool), DNDGKDLDIPA> item in GDOHPHAFIEO)
		{
			if (ECHJIGODBLP(item.Value.EGEJNCMLFMN))
			{
				list.Add((item.Key, item.Value));
			}
		}
		foreach (var item2 in list)
		{
			HJHNNCMCBGH(item2.Item1, item2.Item2);
		}
	}

	internal static Dictionary<string, string> IFKJMPOBOLE(string NLHAGIKOHLB, bool COACFKLJAII, float IMBDBDFDNLH)
	{
		return new Dictionary<string, string>
		{
			{
				COACFKLJAII ? "controlId" : "controlName",
				NLHAGIKOHLB
			},
			{
				"value",
				GDKNILNOIIE(IMBDBDFDNLH)
			}
		};
	}

	private static bool MDLALDMLLGN(AudioProfilerEvent ACCGGGPIHAM, AudioProfilerEvent FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.playerId == FMDHHEJLPML.playerId && ACCGGGPIHAM.audioEpochId == FMDHHEJLPML.audioEpochId && ACCGGGPIHAM.actorId == FMDHHEJLPML.actorId && ACCGGGPIHAM.ownerId == FMDHHEJLPML.ownerId && ACCGGGPIHAM.stackId == FMDHHEJLPML.stackId && ACCGGGPIHAM.contextId == FMDHHEJLPML.contextId && ACCGGGPIHAM.requestId == FMDHHEJLPML.requestId && ACCGGGPIHAM.originId == FMDHHEJLPML.originId && ACCGGGPIHAM.attemptId == FMDHHEJLPML.attemptId && ACCGGGPIHAM.operationId == FMDHHEJLPML.operationId && ACCGGGPIHAM.parentOperationId == FMDHHEJLPML.parentOperationId && ACCGGGPIHAM.thread == FMDHHEJLPML.thread && ACCGGGPIHAM.utcOffsetMinutes == FMDHHEJLPML.utcOffsetMinutes && ACCGGGPIHAM.utcTicks <= FMDHHEJLPML.utcTicks && ACCGGGPIHAM.audioId == FMDHHEJLPML.audioId && ACCGGGPIHAM.path == FMDHHEJLPML.path && ACCGGGPIHAM.scope == FMDHHEJLPML.scope && ACCGGGPIHAM.result == FMDHHEJLPML.result && ACCGGGPIHAM.evidence == FMDHHEJLPML.evidence && ACCGGGPIHAM.reason == FMDHHEJLPML.reason && ACCGGGPIHAM.availability == FMDHHEJLPML.availability && BMNAFHLBKBE(ACCGGGPIHAM.related, FMDHHEJLPML.related))
		{
			return Math.Abs((double)(FMDHHEJLPML.utcTicks - ACCGGGPIHAM.utcTicks) / 10.0 - (double)(FMDHHEJLPML.monotonicUs - ACCGGGPIHAM.monotonicUs)) <= 100000.0;
		}
		return false;
	}

	internal static bool BHLBFGIDEGG(AudioProfilerEvent OIAPNLFMIFI, string NLHAGIKOHLB, double IMBDBDFDNLH)
	{
		bool num;
		if (!AudioProfilerParameterBatch.IOGFAMHKKHL(OIAPNLFMIFI.stage))
		{
			if (OIAPNLFMIFI.stage == "AisacRequested" && OIAPNLFMIFI.sourceId > 0)
			{
				num = OIAPNLFMIFI.playerId > 0;
				goto IL_004d;
			}
		}
		else if (OIAPNLFMIFI.sourceId == 0L)
		{
			num = OIAPNLFMIFI.playerId == 0;
			goto IL_004d;
		}
		goto IL_00ae;
		IL_004d:
		if (num && OIAPNLFMIFI.stackId > 0 && OIAPNLFMIFI.audioEpochId > 0 && OIAPNLFMIFI.availability == "ManagedStackRuntimeDependent" && OIAPNLFMIFI.result == "Requested" && !string.IsNullOrEmpty(NLHAGIKOHLB) && NLHAGIKOHLB.Length <= 256 && !double.IsNaN(IMBDBDFDNLH))
		{
			return !double.IsInfinity(IMBDBDFDNLH);
		}
		goto IL_00ae;
		IL_00ae:
		return false;
	}

	internal static string GDKNILNOIIE(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH != 0f || !float.IsNegativeInfinity(1f / IMBDBDFDNLH))
		{
			return IMBDBDFDNLH.ToString("R", CultureInfo.InvariantCulture);
		}
		return "-0";
	}

	internal void NIJCKENBIHJ()
	{
		GDOHPHAFIEO.Clear();
		AOBAIAMEHOD = long.MaxValue;
	}

	private void HJHNNCMCBGH((string stage, long source, string control, bool numeric) JJHIEGJDPCP, DNDGKDLDIPA AKOPIEPIMGE)
	{
		GDOHPHAFIEO.Remove(JJHIEGJDPCP);
		AudioProfilerParameterBatch parameterBatch = AKOPIEPIMGE.EGEJNCMLFMN.parameterBatch;
		AKOPIEPIMGE.EGEJNCMLFMN.values = new Dictionary<string, string> { 
		{
			parameterBatch.control,
			parameterBatch.runs.get_Item(parameterBatch.runs.Count - 1).value
		} };
		FNHHDHCCKBA(AKOPIEPIMGE.EGEJNCMLFMN);
	}

	internal void LDLOOKIHCMO(AudioProfilerEvent OIAPNLFMIFI, string NLHAGIKOHLB, bool COACFKLJAII, double IMBDBDFDNLH)
	{
		(string, long, string, bool) tuple = (OIAPNLFMIFI.stage, OIAPNLFMIFI.sourceId, NLHAGIKOHLB, COACFKLJAII);
		if (GDOHPHAFIEO.TryGetValue(tuple, out var value) && (!MDLALDMLLGN(value.EGEJNCMLFMN, OIAPNLFMIFI) || OIAPNLFMIFI.monotonicUs < value.EGEJNCMLFMN.monotonicUs || OIAPNLFMIFI.monotonicUs - value.EGEJNCMLFMN.parameterBatch.firstUs >= 1000000))
		{
			HJHNNCMCBGH(tuple, value);
			value = null;
		}
		if (value == null)
		{
			if (GDOHPHAFIEO.Count >= 128)
			{
				(string, long, string, bool) jJHIEGJDPCP = default;
				DNDGKDLDIPA dNDGKDLDIPA = null;
				foreach (KeyValuePair<(string, long, string, bool), DNDGKDLDIPA> item in GDOHPHAFIEO)
				{
					if (dNDGKDLDIPA == null || item.Value.EGEJNCMLFMN.parameterBatch.firstUs < dNDGKDLDIPA.EGEJNCMLFMN.parameterBatch.firstUs)
					{
						dNDGKDLDIPA = item.Value;
						jJHIEGJDPCP = item.Key;
					}
				}
				HJHNNCMCBGH(jJHIEGJDPCP, dNDGKDLDIPA);
			}
			OIAPNLFMIFI.parameterBatch = new AudioProfilerParameterBatch
			{
				control = NLHAGIKOHLB,
				numericControl = COACFKLJAII,
				firstUs = OIAPNLFMIFI.monotonicUs,
				firstUtcTicks = OIAPNLFMIFI.utcTicks
			};
			value = new DNDGKDLDIPA
			{
				EGEJNCMLFMN = OIAPNLFMIFI
			};
			GDOHPHAFIEO.Add(tuple, value);
			AOBAIAMEHOD = Math.Min(AOBAIAMEHOD, OIAPNLFMIFI.monotonicUs + 1000000);
		}
		AudioProfilerParameterBatch parameterBatch = value.EGEJNCMLFMN.parameterBatch;
		int num = (int)(OIAPNLFMIFI.monotonicUs - parameterBatch.firstUs);
		if (parameterBatch.count > 0 && value.IMBDBDFDNLH.Equals(IMBDBDFDNLH) && (IMBDBDFDNLH != 0.0 || 1.0 / IMBDBDFDNLH == 1.0 / value.IMBDBDFDNLH))
		{
			AudioProfilerParameterRun audioProfilerParameterRun = parameterBatch.runs.get_Item(parameterBatch.runs.Count - 1);
			audioProfilerParameterRun.count++;
			audioProfilerParameterRun.lastOffsetUs = num;
			audioProfilerParameterRun.lastFrame = OIAPNLFMIFI.frame;
		}
		else
		{
			string value2 = (AudioProfilerParameterBatch.IOGFAMHKKHL(OIAPNLFMIFI.stage) ? HBLJENBIDPM(IMBDBDFDNLH) : GDKNILNOIIE((float)IMBDBDFDNLH));
			parameterBatch.runs.Add(new AudioProfilerParameterRun
			{
				offsetUs = num,
				value = value2,
				frame = OIAPNLFMIFI.frame
			});
			value.IMBDBDFDNLH = IMBDBDFDNLH;
		}
		parameterBatch.count++;
		value.EGEJNCMLFMN.monotonicUs = OIAPNLFMIFI.monotonicUs;
		value.EGEJNCMLFMN.utcTicks = OIAPNLFMIFI.utcTicks;
		value.EGEJNCMLFMN.frame = OIAPNLFMIFI.frame;
		if (parameterBatch.count >= 256)
		{
			HJHNNCMCBGH(tuple, value);
		}
	}

	private static bool BMNAFHLBKBE(long[] ACCGGGPIHAM, long[] FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == FMDHHEJLPML)
		{
			return true;
		}
		if (ACCGGGPIHAM == null || FMDHHEJLPML == null || ACCGGGPIHAM.Length != FMDHHEJLPML.Length)
		{
			return false;
		}
		for (int i = 0; i < ACCGGGPIHAM.Length; i++)
		{
			if (ACCGGGPIHAM[i] != FMDHHEJLPML[i])
			{
				return false;
			}
		}
		return true;
	}

	internal void MLLJGOONJAF(long NPCCFMGCDCI)
	{
		EOCGNFEPEKM CS_0024_003C_003E8__locals6 = new EOCGNFEPEKM();
		CS_0024_003C_003E8__locals6.now = NPCCFMGCDCI;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals6.now < AOBAIAMEHOD || GDOHPHAFIEO.Count == 0)
		{
			return;
		}
		AOBAIAMEHOD = long.MaxValue;
		NEAOGBMEMGI((AudioProfilerEvent item) =>
		{
			long num = item.parameterBatch.firstUs + 1000000;
			if (num <= CS_0024_003C_003E8__locals6.now)
			{
				return true;
			}
			CS_0024_003C_003E8__locals6._003C_003E4__this.AOBAIAMEHOD = Math.Min(CS_0024_003C_003E8__locals6._003C_003E4__this.AOBAIAMEHOD, num);
			return false;
		});
	}

	internal PHEFDFBBOCO(Action<AudioProfilerEvent> FNHHDHCCKBA)
	{
		this.FNHHDHCCKBA = FNHHDHCCKBA;
	}

	internal void GDILOACCPLF(AudioProfilerEvent OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.stage == "VolumeRoute" && GDOHPHAFIEO.Count != 0)
		{
			NEAOGBMEMGI((AudioProfilerEvent call) => AudioProfilerParameterBatch.IOGFAMHKKHL(call.stage));
		}
		if (OIAPNLFMIFI.kind == "Binding" || OIAPNLFMIFI.kind == "Control" || OIAPNLFMIFI.kind == "Submitted" || OIAPNLFMIFI.kind == "SubmissionFailed" || (OIAPNLFMIFI.kind == "Decision" && OIAPNLFMIFI.result == "Failed") || OIAPNLFMIFI.stage == "GFCriAudioWrapper.Destroy" || (OIAPNLFMIFI.stage == "AisacRequested" && OIAPNLFMIFI.result == "NoTarget"))
		{
			BNEFKGKMONE(OIAPNLFMIFI);
		}
	}

	internal static string HBLJENBIDPM(double IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH != 0.0 || !double.IsNegativeInfinity(1.0 / IMBDBDFDNLH))
		{
			return IMBDBDFDNLH.ToString("R", CultureInfo.InvariantCulture);
		}
		return "-0";
	}
}

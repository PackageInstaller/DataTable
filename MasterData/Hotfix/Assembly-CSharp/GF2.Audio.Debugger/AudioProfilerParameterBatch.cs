using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace GF2.Audio.Debugger;

[Serializable]
public sealed class AudioProfilerParameterBatch
{
	internal const string Policy = "KeyEvidence/2";

	internal const int WindowUs = 1000000;

	internal const int MaxCalls = 256;

	internal const int MaxControlLength = 256;

	[JsonProperty(Required = Required.Always)]
	public string control;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public bool numericControl;

	[JsonProperty(Required = Required.Always)]
	public long firstUs;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public long firstUtcTicks;

	[JsonProperty(Required = Required.Always)]
	public int count;

	[JsonProperty(Required = Required.Always)]
	public List<AudioProfilerParameterRun> runs = new List<AudioProfilerParameterRun>();

	internal long NNPHANMOKMK()
	{
		long num = 160 + (long)(control?.Length ?? 0) * 6L;
		if (runs != null)
		{
			foreach (AudioProfilerParameterRun run in runs)
			{
				num += 160 + (long)(run?.value?.Length ?? 0) * 6L;
			}
		}
		return num;
	}

	private static bool DPBEEHGAIDJ(string EFAOABPGIJN, bool IKEIFINOIDF)
	{
		if (!IKEIFINOIDF)
		{
			if (float.TryParse(EFAOABPGIJN, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !float.IsNaN(result))
			{
				return !float.IsInfinity(result);
			}
			return false;
		}
		if (double.TryParse(EFAOABPGIJN, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !double.IsNaN(result2))
		{
			return !double.IsInfinity(result2);
		}
		return false;
	}

	internal static bool IOGFAMHKKHL(string FGFDEEDIBAO)
	{
		if (!(FGFDEEDIBAO == "CategoryVolumeRequested"))
		{
			return FGFDEEDIBAO == "BusVolumeRequested";
		}
		return true;
	}

	internal static bool GBBBPOFBODO(AudioProfilerEvent OIAPNLFMIFI, out AudioProfilerParameterBatch NFBGPDPNNKD)
	{
		NFBGPDPNNKD = OIAPNLFMIFI.parameterBatch;
		bool flag = IOGFAMHKKHL(OIAPNLFMIFI.stage);
		bool num;
		if (NFBGPDPNNKD != null && !(OIAPNLFMIFI.kind != "Detail"))
		{
			if (!flag)
			{
				if (!(OIAPNLFMIFI.stage != "AisacRequested") && OIAPNLFMIFI.sourceId > 0)
				{
					num = OIAPNLFMIFI.playerId <= 0;
					goto IL_008d;
				}
			}
			else if (OIAPNLFMIFI.sourceId == 0L && OIAPNLFMIFI.playerId == 0L && !NFBGPDPNNKD.numericControl)
			{
				num = OIAPNLFMIFI.result != "Requested";
				goto IL_008d;
			}
		}
		goto IL_0186;
		IL_0186:
		return false;
		IL_008d:
		if (!num && OIAPNLFMIFI.stackId > 0 && OIAPNLFMIFI.audioEpochId > 0 && !string.IsNullOrEmpty(NFBGPDPNNKD.control) && NFBGPDPNNKD.control.Length <= 256 && (!NFBGPDPNNKD.numericControl || ushort.TryParse(NFBGPDPNNKD.control, NumberStyles.None, CultureInfo.InvariantCulture, out var _)) && NFBGPDPNNKD.firstUs >= 0 && OIAPNLFMIFI.monotonicUs >= NFBGPDPNNKD.firstUs && OIAPNLFMIFI.monotonicUs - NFBGPDPNNKD.firstUs < 1000000 && NFBGPDPNNKD.firstUtcTicks >= 0 && NFBGPDPNNKD.firstUtcTicks <= OIAPNLFMIFI.utcTicks && NFBGPDPNNKD.count > 0 && NFBGPDPNNKD.count <= 256 && NFBGPDPNNKD.runs != null && NFBGPDPNNKD.runs.Count != 0 && NFBGPDPNNKD.runs.Count <= NFBGPDPNNKD.count)
		{
			int num2 = 0;
			int num3 = 0;
			foreach (AudioProfilerParameterRun run in NFBGPDPNNKD.runs)
			{
				if (run != null && run.count > 0 && run.count <= NFBGPDPNNKD.count - num2 && run.offsetUs >= num3 && (num2 != 0 || run.offsetUs == 0))
				{
					bool num4;
					if (run.count != 1)
					{
						num4 = !run.lastOffsetUs.HasValue;
					}
					else
					{
						if (run.lastOffsetUs.HasValue)
						{
							goto IL_0227;
						}
						num4 = run.lastFrame.HasValue;
					}
					if (!num4 && DPBEEHGAIDJ(run.value, flag))
					{
						int num5 = run.lastOffsetUs ?? run.offsetUs;
						if (num5 < run.offsetUs || num5 > OIAPNLFMIFI.monotonicUs - NFBGPDPNNKD.firstUs)
						{
							return false;
						}
						num3 = num5;
						num2 += run.count;
						continue;
					}
				}
				goto IL_0227;
				IL_0227:
				return false;
			}
			if (num2 == NFBGPDPNNKD.count)
			{
				return num3 == OIAPNLFMIFI.monotonicUs - NFBGPDPNNKD.firstUs;
			}
			return false;
		}
		goto IL_0186;
	}
}

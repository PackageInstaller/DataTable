using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace GF2.Audio.Debugger;

[Serializable]
public sealed class AudioProfilerParameterRun
{
	[JsonProperty(Required = Required.Always)]
	public int offsetUs;

	[JsonProperty(Required = Required.Always)]
	public string value;

	public int frame = -1;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	[DefaultValue(1)]
	public int count = 1;

	public int? lastOffsetUs;

	public int? lastFrame;
}

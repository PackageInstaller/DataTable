using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGCommand
{
	public const string Dialogue = "Dialogue";

	public const string ShowLive2D = "ShowLive2D";

	public const string HideLive2D = "HideLive2D";

	public const float DefaultLive2DCameraOrthographicSize = 1.15f;

	public const float DefaultLive2DModelY = -0.35f;

	public string type;

	public string lineId;

	public string uiFormat;

	public string displayName;

	public string speaker;

	public string text;

	public string femaleText;

	public int voiceId;

	public int femaleVoiceId;

	public string prefabPath;

	public string femalePrefabPath;

	public string advCharacterName;

	public string advNameText;

	public string advPattern;

	public int expressionIndex = -1;

	public string position = "Left";

	[DefaultValue(1f)]
	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float scale = 1f;

	public string expression;

	[JsonIgnore]
	public string expressionSequence;

	public string motion;

	public bool motionLoop = true;

	[DefaultValue(1024)]
	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public int renderTextureWidth = 1024;

	[DefaultValue(1024)]
	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public int renderTextureHeight = 1024;

	[DefaultValue(1.15f)]
	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float cameraOrthographicSize = 1.15f;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float modelX;

	[DefaultValue(-0.35f)]
	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float modelY = -0.35f;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float modelZ;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float uiOffsetX;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public float uiOffsetY;

	public float advX;

	public float advY;

	public float advZ;

	public float advPivotX = 0.5f;

	public float advPivotY = 0.5f;

	public float advScale = 1f;

	public string renderTextureMode;

	public float renderRectX;

	public float renderRectY;

	public float renderRectWidth;

	public float renderRectHeight;

	public float renderTextureScale = 1f;
}

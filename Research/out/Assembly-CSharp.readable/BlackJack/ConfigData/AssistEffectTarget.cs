using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AssistEffectTarget
{
	[OriginalName("AssistEffectTarget_Unknow")]
	AssistEffectTarget_Unknow,
	[OriginalName("AssistEffectTarget_Self")]
	AssistEffectTarget_Self,
	[OriginalName("AssistEffectTarget_Enemy")]
	AssistEffectTarget_Enemy,
	[OriginalName("AssistEffectTarget_Both")]
	AssistEffectTarget_Both
}

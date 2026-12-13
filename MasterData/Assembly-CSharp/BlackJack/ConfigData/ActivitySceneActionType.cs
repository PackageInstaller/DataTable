using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivitySceneActionType
{
	[OriginalName("ActivitySceneActionType_None")]
	ActivitySceneActionType_None,
	[OriginalName("ActivitySceneActionType_Dialogue")]
	ActivitySceneActionType_Dialogue,
	[OriginalName("ActivitySceneActionType_CameraFocus")]
	ActivitySceneActionType_CameraFocus,
	[OriginalName("ActivitySceneActionType_PlayAnimation")]
	ActivitySceneActionType_PlayAnimation,
	[OriginalName("ActivitySceneActionType_Music")]
	ActivitySceneActionType_Music,
	[OriginalName("ActivitySceneActionType_PlaySceneObjAnimation")]
	ActivitySceneActionType_PlaySceneObjAnimation,
	[OriginalName("ActivitySceneActionType_ActiveSceneObj")]
	ActivitySceneActionType_ActiveSceneObj,
	[OriginalName("ActivitySceneActionType_DeactiveSceneObj")]
	ActivitySceneActionType_DeactiveSceneObj
}

using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class FreedomDialogConfig : ScriptableObject
{
	public int groupId;

	public List<FreedomDialogData> freedomDialogDataDict;

	[Tooltip("自由对话通过外部逻辑播放(比如剧情)时会默认直接执行播放完成回调，选中后将变为在自由对话播放完成后再执行")]
	public bool invokeExternalEndCbOnPlayEnd;
}

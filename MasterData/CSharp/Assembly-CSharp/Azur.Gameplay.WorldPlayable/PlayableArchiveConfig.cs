using System;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

[Serializable]
public class PlayableArchiveConfig
{
	public int archiveId;

	public string archiveName;

	public EArchiveInfoType infoType;

	public EArchiveCleanMode cleanMode;

	[Tooltip("玩法存档在玩法生命周期的哪个节点自动应用,配置为无则不会自动应用")]
	public EArchiveAutoApplyMode autoApplyMode;

	public string comment;
}

using System;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public struct ViewPlayerInfoParam
{
	public uint playerId;

	public Action callback;

	public EFriendTeamType teamType;

	public Vector2 pos;

	public Action<int> onSelectCallback;

	public bool isNotOpenPage;

	public bool clickBgClose;

	public bool clickCloseByUpdate;

	public ViewPlayerInputData inputData;

	public bool isHideFriendBtn;
}

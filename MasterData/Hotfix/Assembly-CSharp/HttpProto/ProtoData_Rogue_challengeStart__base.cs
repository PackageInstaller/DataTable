using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Rogue_challengeStart__base
{
	public int area;

	public int difficulty;

	public int floor;

	public int templateType;

	public int[] team;

	public int[] hpList;

	public int[] hpMaxList;

	public bool finished;

	public bool isSuccess;

	public bool isLastFightWin;

	public int currentEventIndex;

	public ProtoData_Rogue_challengeStart__baseOptionEventTodo[] optionEventList;

	public ProtoData_Rogue_challengeStart__baseBag bag;

	public ProtoData_Rogue_challengeStart__baseShop[] shop;

	public ProtoData_Rogue_BagChangeInfo[] tempBagChange;

	public ProtoData_Rogue_Refresh refresh;

	public int state;

	public int[] option;

	public int[] optionEventID;

	public int[] optionType;

	public int[] previewOption;

	public int[] previewOptionType;

	public int lastRoomType;

	public int lastRoomEventId;

	public int dungeon_id;

	public ProtoData_Item[] extra_output;

	public ProtoData_Item[] treasure_output;

	public ProtoData_Item[] treasure_output_extra;

	public int output_multiple_limit_num;

	public bool saveNow;

	public ProtoData_Rogue_challengeStart__baseOptionalEventSave optionalEventSave;

	public ProtoData_Rogue_challengeStart__baseEvent[] eventStack;

	public int lastEventId;

	public ProtoData_Rogue_challengeStart__baseBattleParam difficultyRate;
}

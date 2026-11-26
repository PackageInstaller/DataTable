namespace Azur.Gameplay.EditorTool;

public interface IGraphDataContainer
{
	int blueprintId { get; set; }

	int bevTreeId { get; set; }

	int fsmId { get; set; }

	string blueprintIntParam { get; set; }

	string blueprintFloatParam { get; set; }

	string blueprintBoolParam { get; set; }

	string blueprintStringParam { get; set; }

	string bevTreeIntParam { get; set; }

	string bevTreeFloatParam { get; set; }

	string bevTreeBoolParam { get; set; }

	string bevTreeStrParam { get; set; }

	string fsmIntParam { get; set; }

	string fsmFloatParam { get; set; }

	string fsmBoolParam { get; set; }

	string fsmStrParam { get; set; }

	string blueprintParamCommentsStr { get; set; }

	string bevTreeParamCommentsStr { get; set; }

	string fsmParamCommentsStr { get; set; }
}

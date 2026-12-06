using UnityEngine;

namespace EditorPlugins.GFAutoBuild;

[RequireComponent(typeof(BoxCollider))]
public class GFAutoBuildCoverNode : MonoBehaviour
{
	public CCMGMCBNNJI coverType = CCMGMCBNNJI.半身掩体;

	[JDIMOFDFJIA]
	public int logicID;

	public bool clearGrassDecorator = true;

	public bool clearDetailDecorator = true;

	[HideInInspector]
	public bool isChanged;

	[HideInInspector]
	public bool isEditorMode;
}

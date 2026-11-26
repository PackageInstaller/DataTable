using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellJigsawBlock : UIModule
{
	private const string IMG_BRICK = "img_brick";

	private LImage m_imgBrick;

	public JigsawBlock cellBlockData;

	private string m_TextureFormatString = "Assets/Arts/UI/Page/Pipepuzzle/tex_pipepuzzle_btn";

	private int posX = -1;

	private int posY = -1;

	private JigsawBlockStatus blockStatus;

	public Vector2Int GridPos => new Vector2Int(posX, posY);

	public JigsawBlockStatus Status
	{
		get
		{
			return blockStatus;
		}
		set
		{
			blockStatus = value;
			SetBlockStatus();
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBrick = bind.GetComponent<LImage>("img_brick");
	}

	public override void Created()
	{
	}

	public void InitData(JigsawBlock data, int cx, int cy)
	{
		cellBlockData = data;
		posX = cx;
		posY = cy;
		m_imgBrick.LoadSprite(GetSpritePath() + ".png", isAtlas: false);
	}

	private string GetSpritePath()
	{
		if (!cellBlockData.isObstacle)
		{
			return m_TextureFormatString + "_brick_04";
		}
		return m_TextureFormatString + "_darkbrick_blank";
	}

	private void SetBlockStatus()
	{
		switch (blockStatus)
		{
		case JigsawBlockStatus.Empty:
			m_imgBrick.color = Color.white;
			break;
		case JigsawBlockStatus.Placed:
			m_imgBrick.color = Color.black;
			break;
		case JigsawBlockStatus.Valid:
			m_imgBrick.color = Color.yellow;
			break;
		case JigsawBlockStatus.Invalid:
			m_imgBrick.color = Color.red;
			break;
		}
	}
}

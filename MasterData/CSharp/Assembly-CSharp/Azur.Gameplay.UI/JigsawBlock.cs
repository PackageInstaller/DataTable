namespace Azur.Gameplay.UI;

public class JigsawBlock
{
	public bool isObstacle;

	public int m_posX;

	public int m_posY;

	public JigsawBlock(int x, int y, bool isObstacle)
	{
		m_posX = x;
		m_posY = y;
		this.isObstacle = isObstacle;
	}
}

namespace Azur.Gameplay.UI;

public class PipeBlock
{
	public PipeBlockType type;

	public bool canRotate;

	public bool lightened;

	public int originalRotate;

	public short currentRotate;

	public short connect => Rotate(originalRotate + currentRotate);

	public PipeBlock(PipeBlockType type, bool canRotate, short originalRotate, short currentRotate, bool lightened)
	{
		this.type = type;
		this.canRotate = canRotate;
		this.originalRotate = originalRotate;
		this.currentRotate = currentRotate;
		this.lightened = lightened;
	}

	public PipeBlock(int data, bool canRotate)
	{
		type = (PipeBlockType)((data >> 2) & 0xF);
		originalRotate = data & 3;
		currentRotate = 0;
		this.canRotate = canRotate;
		lightened = false;
	}

	private short Rotate(int direction)
	{
		short num = (short)type;
		int num2 = direction % 4;
		return (short)(((num >> num2) | (num << 4 - num2)) & 0xF);
	}

	private int GetReverseDirection(int direction)
	{
		return direction switch
		{
			0 => 2, 
			1 => 3, 
			2 => 0, 
			3 => 1, 
			_ => 0, 
		};
	}

	public bool IsConnected(PipeBlock other, int direction)
	{
		if ((connect & (1 << 3 - direction)) != 0)
		{
			return (other.connect & (1 << 3 - GetReverseDirection(direction))) != 0;
		}
		return false;
	}
}

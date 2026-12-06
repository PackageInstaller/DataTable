using System.IO;

namespace BehaviorDesigner.Runtime;

internal class DefaultAssetLoader : IAssetLoader
{
	public BehaviorSource LoadBehaviorSource(string path, BehaviorSource parentSource)
	{
		return new BehaviorSource(File.ReadAllBytes(path), parentSource);
	}

	public void BattleCoreThreadStop(bool block)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public DefaultAssetLoader()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}

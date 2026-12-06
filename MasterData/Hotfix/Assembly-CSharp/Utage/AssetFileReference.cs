using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/File/AssetFileReference")]
public class AssetFileReference : MonoBehaviour
{
	private AssetFile file;

	public AssetFile File => file;

	public void Init(AssetFile file)
	{
		this.file = file;
		this.file.Use(this);
	}

	private void OnDestroy()
	{
		file.Unuse(this);
	}

	public AssetFileReference()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public struct EntryInfo(AttributeEntry attribute)
{
	public int key = attribute.key;

	public int i32Value = attribute.i32Value;

	public float f32Value = attribute.f32Value;

	public bool boolValue = attribute.boolValue;

	public string strValue = attribute.strValue;

	public long i64Value = attribute.i64Value;

	public static EntryInfo nulLInfo;
}

using Lens.Framework;

namespace Lens.Gameplay.UI;

public class CellSatietyEffectData : IClass
{
	public bool HasSelect;

	public float Satiety;

	public int CellId;

	public bool IsPetSatiety;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		HasSelect = false;
		CellId = 0;
		Satiety = 0f;
		IsPetSatiety = false;
	}
}

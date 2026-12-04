using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetHatchEnd : UIBaseData
{
	public readonly List<long> petIds = new List<long>();

	public static UD_PetHatchEnd GetFromPool(IEnumerable<long> petIds)
	{
		UD_PetHatchEnd uD_PetHatchEnd = ClassPool<UD_PetHatchEnd>.Get();
		uD_PetHatchEnd.petIds.AddRange(petIds);
		return uD_PetHatchEnd;
	}

	public override void OnPoolReset()
	{
		petIds.Clear();
	}
}

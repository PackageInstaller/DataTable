namespace BlackJack.ProjectU.Common;

public interface IStaticActorStarCrystalDataContainer : ICommonActorStarCrystalDataContainer
{
	bool _0024Lod(int p1, int p2, out int p3);

	int _0024mod(int p1);

	bool _0024Mod(int p1, int p2, out int p3);

	int _0024nod(int p1);

	bool _0024Ood(int p1, int p2, out int p3);

	int _0024pod(int p1);

	CharacterStarCrystalInfo _0024Pod();

	bool _0024Nod(int p1, CharacterStarCrystalCondenseLog p2, out int p3);

	CharacterStarCrystalCondenseLog _0024ood(int p1);
}

using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFightBase : IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	bool _0024Had();

	bool _0024iad();

	bool _0024Iad();

	BattleTeamBase _0024Nad();

	BattleActorBase _0024oad();

	void _0024Oad(BattleActorChar p1);

	void _0024lZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, bool p5);

	void _0024jAd(BattleViewProcessType p1);

	void _0024JAd(FightCmd p1);

	void _0024kAd(int p1);

	BattleActorChar _0024KAd();

	bool _0024lAd(ControllerId p1, int p2, out int p3);

	bool _0024LAd(ControllerId p1, int p2);

	bool _0024mAd(ControllerId p1, int p2);

	bool _0024MAd(ControllerId p1, int p2, Grid2D p3);

	bool _0024nAd(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, Grid2D p6, out int p7, List<int> p8 = null, bool p9 = false);

	bool _0024NAd(ControllerId p1, int p2, Grid2D p3, out int p4);

	bool _0024oAd(ControllerId p1, int p2, Grid2D p3, bool p4, out int p5);

	bool _0024OAd(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6);

	bool _0024pAd(ControllerId p1, out int p2);

	void _0024PAd(ControllerId p1, bool p2);

	bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3);

	bool _0024qAd(ControllerId p1, int p2, Grid2D p3, out int p4);

	bool _0024ZZC(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6);

	bool _0024aad(ControllerId p1, int p2, out int p3);

	bool _0024Aad(ControllerId p1, int p2, Grid2D p3, Grid2D p4, out int p5);

	bool _0024bad(ControllerId p1, int p2, out int p3);

	bool _0024cad(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5);

	bool _0024WAd(ControllerId p1, string p2, out int p3);

	void _0024had();

	void _0024RBd(IEnumerator p1);

	BattleActorChar _0024sBd();

	void _0024SBd(BattleActorChar p1);

	BattleActorChar _0024tBd();

	void _0024TBd(BattleActorChar p1);

	FightCtx _0024rad();

	MovePassThroughInfo _0024Rad();

	BattleActorWeatherBuf _0024sad();

	void _0024Sad(BattleActorWeatherBuf p1);

	BattleActorEnclosureBuf _0024tad();

	void _0024Tad(BattleActorEnclosureBuf p1);

	void _0024vad(BattleActorBase p1, SkillTypeEnum p2, int p3, bool p4);

	void _0024Vad(BattleActorBase p1, CharacterEquipType p2, int p3);

	void _0024wad(BattleActorBase p1, CharacterEquipType p2);

	void _0024Wad(BattleActorBase p1);

	void _0024uad(BattleActorChar p1);

	void _0024pFd(BattleActorChar p1);

	void _0024Uad(BattleActorChar p1);

	void _0024xad(BattleActorChar p1);

	void _0024Xad();

	void _0024yad();

	void _0024Yad();

	void _0024zad(ActorBufCreateAreaBySelfLocation p1);

	void _0024Zad(ActorBufCreateAreaBySelfLocation p1);

	void _0024aAd();

	void _0024AAd(BattleGrid p1, BattleGrid p2);

	void _0024BAd();

	void _0024bAd(int p1);

	void _0024wAd(BattleEvent p1);

	string _0024cAd();

	void _0024CAd(string p1);

	bool _0024dAd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, Dictionary<PropertiesId, Fix64> p8, out BattleActorBase p9, out int p10, BattleActorBase p11 = null, bool p12 = false, int p13 = 0);

	bool _0024DAd(CharInstanceInfo p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9 = null, Dictionary<PropertiesId, Fix64> p10 = null, bool p11 = false);

	bool _0024EAd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, out BattleActorBase p9, out int p10, BattleActorChar p11, bool p12 = false, Dictionary<PropertiesId, Fix64> p13 = null);

	bool _0024fAd(int p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9);

	bool _0024gAd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9);

	bool _0024FAd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9);

	bool _0024GAd(int p1, BattleTeamBase p2, Grid2D p3, out BattleActorBase p4, out int p5);

	bool _0024tZC(BattleTeamBase p1, int p2, out int p3);

	SkillCastPreview _0024hAd();

	void _0024HAd(SkillCastPreview p1);

	bool _0024iAd();

	bool _0024iZC();

	bool _0024Bad();

	ActorSkillBase _0024IAd();

	Grid2D _0024TZC(BattleActorSouShenMonsterRefiner p1, BattleSouShenCard p2, List<Grid2D> p3);

	Grid2D _0024uZC(BattleActorSouShenMonsterRefiner p1, IEnumerable<int> p2, List<Grid2D> p3);

	void _0024IZC(int p1);

	int _0024jZC(ControllerId p1);

	void _0024fad(BattleEvent p1);

	bool _0024uBd(int p1);

	void _0024UBd(IBattleMapChangeObserver p1);

	void _0024vBd(IBattleMapChangeObserver p1);
}

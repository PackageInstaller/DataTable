using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorBufContainer
{
	ActorBufBase _0024QBC(int _1);

	ActorBufBase _0024rBC(int _1, BattleActorChar _1);

	ActorBufBase _0024TBC(int _1);

	List<ActorBufBase> _0024uBC();

	List<ActorBufBase> _0024UBC();

	List<ActorBufBase> _0024vBC();

	IEnumerable<ActorBufBase> _0024VBC();

	List<ActorBufBase> _0024wBC(BufFuncType _1);

	List<T> _0024wBC<T>(BufFuncType _1) where T : ActorBufBase;

	IEnumerable<T> _0024WBC<T>(BufFuncType _1) where T : ActorBufBase;

	int _0024xBC();

	void _0024XBC(BufFuncType _1, bool _1 = false);

	List<ActorBufBase> _0024yBC(List<BufFuncType> _1);

	IEnumerable<ActorBufBase> _0024YBC(List<BufFuncType> _1);

	IEnumerable<ActorBufBase> _0024zBC(BufCategory _1);

	IEnumerable<ActorBufBase> _0024acC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null);

	IEnumerable<ActorBufBase> _0024AcC();

	IEnumerable<ActorBufBase> _0024bcC();

	ActorBufBase _0024BcC(ActorBufCreateAreaBySelfLocation _1);

	void _0024ccC(ActorBufCreateAreaBySelfLocation _1);

	ActorBufBase _0024CcC(ActorBufAura _1);

	List<ActorBufBase> _0024ZBC(int _1, List<ActorBufBase> _1 = null);

	bool _0024FcC(FightLogicFlag _1, bool _1 = false);

	bool _0024gcC(bool _1, bool _1 = true);

	bool _0024GcC(FightLogicFlag _1, List<int> _1, bool _1 = true);

	void _0024hcC(BufDetachPeriod _1);

	bool _0024HcC(int _1, int _1, bool _1, bool _1 = false);

	void _0024jcC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true);

	void _0024JcC(ActorBufBase _1);

	void _0024kcC(int _1);

	void _0024KcC(ActorBufBase _1, int _1);

	int _0024lcC(BufCategory _1, int _1, bool _1);

	int _0024LcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false);

	int _0024mcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false);

	int _0024UcC(int _1, int _1, bool _1);

	int _0024vcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null);

	int _0024VcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null);

	void _0024wcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1);

	int _0024WcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1);

	void _0024xcC();

	void _0024XcC(IEnumerable<int> _1);

	void _0024ycC();

	bool _0024zcC();

	bool _0024ZcC();

	bool _0024aCC();

	bool _0024ACC(BattleActorBase _1);

	bool _0024bCC(BattleActorBase _1);

	bool _0024BCC(BattleActorBase _1, bool _1 = false);

	bool _0024cCC(BattleActorBase _1);

	bool _0024CCC();

	bool _0024dCC();

	void _0024eCC();

	bool _0024ECC();

	IEnumerable<ActorBufBase> _0024dcC();

	bool _0024DcC();

	void _0024ecC(bool _1 = true);

	List<ActorBufBase> _0024fcC();

	bool _0024EcC();

	bool _0024fCC(BufCategory _1);

	bool _0024FCC(BufCategory _1);

	int _0024gCC(BufCategory _1);

	void _0024RBC();

	void _0024sBC();

	void _0024SBC();

	void _0024tBC();

	int _0024icC(int _1, bool _1 = false);

	ActorBufExtraMove _0024IcC();

	int _0024McC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1);

	void _0024GCC();

	int _0024ncC(IEnumerable<BufCategory> _1, int _1, int _1);

	void _0024NcC(int _1, int _1, int _1);

	List<BufCategory> _0024ocC();

	void _0024OcC(int _1);

	void _0024pcC(BufSrcType _1, List<int> _1, List<int> _1);

	void _0024PcC(ActorBufBase _1);

	void _0024qcC(ActorBufBase _1);

	void _0024QcC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new();

	bool _0024rcC(HealInfo _1);

	void _0024RcC(IBufProvider _1);

	void _0024scC(BufSrcType _1, int _1);

	void _0024ScC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1);

	bool _0024tcC(ActorBufBase _1, bool _1);

	void _0024TcC();

	void _0024ucC();
}

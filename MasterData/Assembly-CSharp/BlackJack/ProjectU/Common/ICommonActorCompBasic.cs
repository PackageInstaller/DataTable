using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompBasic : ICommonActorComp, ICommonActorBasic
{
	int _0024YiC();

	void _0024ziC();

	void _0024ZiC(int _1);

	void _0024aIC();

	void _0024AIC(Action _1);

	void _0024bIC(Action _1);

	void _0024BIC(Action _1);

	void _0024cIC(Action _1);

	ConfigDataCharacterBaseInfo _0024CIC();

	ConfigDataCharacterInfo _0024dIC();

	void _0024DIC(ActorSign? _1);

	void _0024eIC(CareerType? _1);

	void _0024EIC(List<int> _1);

	void _0024fIC(int? _1);

	void _0024FIC(int _1);

	void _0024gIC(int _1);
}

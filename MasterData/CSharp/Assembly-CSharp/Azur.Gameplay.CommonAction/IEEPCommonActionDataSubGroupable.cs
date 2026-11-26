namespace Azur.Gameplay.CommonAction;

public interface IEEPCommonActionDataSubGroupable
{
	bool overrideIndexConstraint { get; }

	EEPIndexSourceData indexSourceData { get; }
}

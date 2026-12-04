namespace IQIGame.Onigao.GamePlay;

public interface IConditionDynCfgKeyEntityPropFetcher : IConditionEntityPropTypeFetcher
{
	int GetValueFromDynCfgKey(string key);
}

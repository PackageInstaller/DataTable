namespace Lens.Gameplay.Managers;

public readonly struct SetterHandle<TLayer>
{
	public readonly long tokenId;

	public readonly TLayer layer;

	public readonly ESetterStatus applyStatus;

	public bool isValid
	{
		get
		{
			if (applyStatus != ESetterStatus.UnUse)
			{
				return SetterStorage.IsSetterValid(tokenId);
			}
			return false;
		}
	}

	public ESetterStatus status
	{
		get
		{
			if (applyStatus != ESetterStatus.UnUse)
			{
				return SetterStorage.GetStatus(tokenId, layer);
			}
			return ESetterStatus.UnUse;
		}
	}

	public SetterHandle(long tokenId, TLayer layer, ESetterStatus applyStatus)
	{
		this.tokenId = tokenId;
		this.layer = layer;
		this.applyStatus = applyStatus;
	}

	public bool Cancel()
	{
		return SetterStorage.Cancel(tokenId, layer);
	}

	public void OnApply()
	{
		SetterStorage.GetSetter(tokenId);
	}
}
public readonly struct SetterHandle
{
	public readonly long tokenId;

	public readonly int layer;

	public readonly ESetterStatus applyStatus;

	public bool isValid
	{
		get
		{
			if (applyStatus != ESetterStatus.UnUse)
			{
				return SetterStorage.IsSetterValid(tokenId);
			}
			return false;
		}
	}

	public ESetterStatus status
	{
		get
		{
			if (applyStatus != ESetterStatus.UnUse)
			{
				return SetterStorage.GetStatus(tokenId, layer);
			}
			return ESetterStatus.UnUse;
		}
	}

	public SetterHandle(long tokenId, int layer, ESetterStatus applyStatus)
	{
		this.tokenId = tokenId;
		this.layer = layer;
		this.applyStatus = applyStatus;
	}

	public bool Cancel()
	{
		return SetterStorage.Cancel(tokenId, layer);
	}
}

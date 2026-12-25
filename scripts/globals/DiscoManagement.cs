using Godot;
using System;

public partial class DiscoManagement : Node
{
	[Signal]
	public delegate void PartyStartedEventHandler();
	
	// Variables
	public float Money = 20.0f;
	public float LastPartyNet = 0.0f;
	public float Reputation = 0.0f;
	public float Filth = 0.0f;
	public int TrashCount = 0;
	public int FoodCount = 0;
	public int DrinkCount = 0;
	public bool IsParty = false;

	// Consts
	private const float DEFAULT_PARTY_COST = 30.0f;
	private const float DEFAULT_PARTY_EARN = 10.0f;
	private const float DEFAULT_TRASH_COST = 10.0f;
	private const int MAX_FOOD_STORAGE = 3;
	private const int MAX_DRINK_STORAGE = 8;
	private const float FOOD_BUY_PRICE = 5.0f;
	private const float FOOD_SELL_PRICE = 10.0f;
	private const float DRINK_BUY_PRICE = 2.0f;
	private const float DRINK_SELL_PRICE = 5.0f;

	public void CalculateMoney()
	{
		float earn = DEFAULT_PARTY_EARN + FoodCount * FOOD_SELL_PRICE + DrinkCount * DRINK_SELL_PRICE - TrashCount * DEFAULT_TRASH_COST; // Receita da festa
		LastPartyNet = earn - DEFAULT_PARTY_COST;
		Money += LastPartyNet;
	}
	
	public void StartParty()
	{
		IsParty = true;
		Money += 55.5f;
		EmitSignal(SignalName.PartyStarted);
	}
}

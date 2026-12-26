using Combat.ValueModifiers;
using Combat;

public sealed class MarkEffect : EntityEffect
{
    private MarkIncomingDamageValueModifier _incomingDamageValueModifier;
    
    public override EntityEffectType EffectType => EntityEffectType.Negative;

    protected override void OnInitialized()
    {
        _incomingDamageValueModifier = new MarkIncomingDamageValueModifier(ArgumentsContainer.GetArgument<float>("IncomingDamageModifier"));
    }

    public override void ApplyToEntity()
    {
        Entity.ValueModifierContainer.DamageReceiverContainer.Add(_incomingDamageValueModifier);
    }

    public override void RemoveFromEntity()
    {
        Entity.ValueModifierContainer.DamageReceiverContainer.Remove(_incomingDamageValueModifier);
    }

    private sealed class MarkIncomingDamageValueModifier : ValueModifier
    {
        private readonly float _incomingDamageMultChange;
        
        public MarkIncomingDamageValueModifier(float incomingDamageMultChange)
        {
            _incomingDamageMultChange = incomingDamageMultChange;
        }

        public override float GetMultChange(CombatEntity otherEntity, float value) => _incomingDamageMultChange;
    }
}
using UnityEngine;

public class RendererOnOffExample : MonoBehaviour
{
    // �_�ł�����Ώ�
    [SerializeField] private Renderer _target1;
    [SerializeField] private Renderer _target2;
    // �_�Ŏ���[s]
    [SerializeField] private float _cycle = 1;

    private bool _isBlinking;
    private double _time;
    private int blink;

    public void BeginBlink()
    {
        // �_�Œ��͉������Ȃ�
        if (_isBlinking) return;

        _isBlinking = true;

        // ���Ԃ��J�n���_�ɖ߂�
        _time = 0;
    }

    public void EndBlink()
    {
        _isBlinking = false;

        // ������Ԃɖ߂�
        _target1.enabled = true;
        _target2.enabled = true;
    }

    private void Start()
    {
        _target1.enabled = true;
        _target2.enabled = true;
    }


    private void Update()
    {
        if (!_isBlinking) return;

        // �����������o�߂�����
        _time += Time.deltaTime;

        // ����cycle�ŌJ��Ԃ��l�̎擾
        // 0�`cycle�͈̔͂̒l��������
        var repeatValue = Mathf.Repeat((float)_time, _cycle);

        // ��������time�ɂ����閾�ŏ�Ԃ𔽉f
        _target1.enabled = (repeatValue >= _cycle * 0.5f);
        _target2.enabled = (repeatValue >= _cycle * 0.5f);

        if (_time >= 5)
        {
            EndBlink();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            GetComponent<AudioSource>().Play();
            BeginBlink();
        }

        
    }
}
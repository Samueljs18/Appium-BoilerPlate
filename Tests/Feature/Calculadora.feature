#language: pt

Funcionalidade: Calculadora
Classe de teste criada para validar funcionalidades do modulo calculadora

@Calculadora
Cenario: Validar apresentação da interface inicial da calculadora
	Entao Valido que aplicativo de calculadora foi iniciado

@Calculadora
Cenario: Validar se funcionalidade de soma está de acordo com o esperado
	Quando Clico no numero Oito
	E Clico no botão mais
	E Seleciono o Numero Sete
	E Clico no botao Igual
	Entao Valido que resultado final foi o valor Quinze

@Calculadora
Cenario: Validar se funcionalidade de multiplicação está de acordo com o esperado
	Quando Seleciono o Numero Sete
	E Clico no botão multiplicacao
	E Seleciono o Numero Sete
	E Clico no botao Igual
	Entao Valido que resultado final foi o valor Quarenta e nove
